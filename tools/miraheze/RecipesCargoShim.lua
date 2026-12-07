-----------------------------------------------------------------
-- Miraheze n'a pas Cargo : les requêtes de ce module (mw.ext.cargo.query('Recipes', ...)) sont émulées sur
-- Module:Recipes/data, généré depuis les pages Recipes_*_register par tools/miraheze_compat.py. Mêmes lignes que celles
-- qu'enregistrait p.register (#cargo_store), mêmes clauses where (=, <>, LIKE, NOT LIKE, HOLDS [LIKE], IS [NOT] NULL,
-- AND, OR, parenthèses ; insensibles à la casse comme MySQL), groupBy, orderBy et limit.
-- Inséré par tools/miraheze_compat.py.
local cargoRows

local function cargoLoadRows()
	if cargoRows then
		return cargoRows
	end
	local frame = currentFrame or mw.getCurrentFrame()
	local function ex(v)
		v = trim(v or '')
		if v:find('{{', 1, true) then
			v = trim(frame:preprocess(v))
		end
		return v
	end
	-- champs d'ingrédients (normalisés, triés) calculés seulement si une requête les lit : une page qui appelle
	-- {{recipes/extract}} 80 fois (Crafting materials) dépassait sinon le temps alloué aux scripts
	local lazy = {
		__index = function(row, key)
			if key ~= 'ingredients' and key ~= 'ings' and key ~= 'args' then
				return nil
			end
			local ingredients = {}
			for j, pair in ipairs(row._raw.ings) do
				ingredients[j] = {ex(pair[1]), ex(pair[2])}
			end
			local serialized = ''
			for _, v in ipairs(ingredients) do
				serialized = serialized .. '^' .. v[1] .. '‡' .. v[2]
			end
			local sorted = {}
			for j, v in ipairs(ingredients) do
				sorted[j] = v
			end
			table.sort(sorted, function(a, b) return a[1] < b[1] end)
			local list, full = {}, ''
			for _, v in ipairs(sorted) do
				local s = normalize(v[1])
				list[#list + 1] = s
				full = full .. '^' .. s .. v[2]
			end
			rawset(row, 'ingredients', list)
			rawset(row, 'ings', mw.ustring.sub(full, 2))
			rawset(row, 'args', mw.ustring.sub(serialized, 2))
			return rawget(row, key)
		end
	}
	cargoRows = {}
	for i, r in ipairs(mw.loadData('Module:Recipes/data')) do
		cargoRows[i] = setmetatable({
			-- comme Cargo : chaînes vides pour les champs texte vides, nil (NULL) pour historical
			result = ex(r.result),
			resultimage = ex(r.image),
			resulttext = ex(r.text),
			amount = ex(r.amount),
			historical = r.historical and '1' or nil,
			station = normalizeStation(ex(r.station)),
			_raw = r,
			_i = i,
		}, lazy)
	end
	return cargoRows
end

local function cargoLower(v)
	return mw.ustring.lower(mw.text.trim(tostring(v)))
end

-- motif LIKE de SQL -> motif Lua (sur des chaînes en minuscules)
local function cargoLikePattern(p)
	local out = {'^'}
	for c in mw.ustring.gmatch(cargoLower(p), '.') do
		if c == '%' then
			out[#out + 1] = '.-'
		elseif c == '_' then
			out[#out + 1] = '.'
		elseif c:match('^[%^%$%(%)%%%.%[%]%*%+%-%?]$') then
			out[#out + 1] = '%' .. c
		else
			out[#out + 1] = c
		end
	end
	out[#out + 1] = '$'
	return table.concat(out)
end

local function cargoTokens(s)
	local tokens, i, n = {}, 1, #s
	while i <= n do
		local c = s:sub(i, i)
		if c:match('%s') then
			i = i + 1
		elseif c == '(' or c == ')' or c == '=' then
			tokens[#tokens + 1] = {k = c}
			i = i + 1
		elseif s:sub(i, i + 1) == '<>' or s:sub(i, i + 1) == '!=' then
			tokens[#tokens + 1] = {k = '<>'}
			i = i + 2
		elseif c == "'" or c == '"' then
			local buf, j = {}, i + 1
			while j <= n do
				local d = s:sub(j, j)
				if d == '\\' and j < n then
					buf[#buf + 1] = s:sub(j + 1, j + 1)
					j = j + 2
				elseif d == c then
					break
				else
					buf[#buf + 1] = d
					j = j + 1
				end
			end
			tokens[#tokens + 1] = {k = 'str', v = table.concat(buf)}
			i = j + 1
		else
			local word = s:match('^[%w_]+', i)
			if not word then
				error('Recipes (Cargo émulé) : caractère inattendu dans where : ' .. c)
			end
			local up = word:upper()
			if up == 'AND' or up == 'OR' or up == 'NOT' or up == 'LIKE' or up == 'HOLDS' or up == 'IS' or up == 'NULL' then
				tokens[#tokens + 1] = {k = up}
			else
				tokens[#tokens + 1] = {k = 'id', v = word}
			end
			i = i + #word
		end
	end
	return tokens
end

local function cargoCompile(where)
	local tokens, pos = cargoTokens(where or ''), 1
	local function peek() return tokens[pos] and tokens[pos].k end
	local function take(k)
		local t = tokens[pos]
		if not t or (k and t.k ~= k) then
			error('Recipes (Cargo émulé) : clause where non comprise : ' .. where)
		end
		pos = pos + 1
		return t
	end
	local expr
	local function comparison()
		local field = take('id').v
		local function values(row)
			local v = row[field]
			if type(v) == 'table' then
				return v
			end
			return {v}
		end
		local k = peek()
		if k == 'IS' then
			take()
			local negate = peek() == 'NOT'
			if negate then take() end
			take('NULL')
			return function(row) return (row[field] == nil) ~= negate end
		end
		local holds = k == 'HOLDS'
		if holds then
			take()
			k = peek()
		end
		local negate = k == 'NOT'
		if negate then
			take()
			k = peek()
		end
		local op = take().k
		local value = take('str').v
		local test
		if op == 'LIKE' then
			local pattern = cargoLikePattern(value)
			test = function(v) return mw.ustring.find(cargoLower(v), pattern) ~= nil end
		elseif op == '=' or (holds and op ~= '<>') then
			local lv = cargoLower(value)
			test = function(v) return cargoLower(v) == lv end
		elseif op == '<>' then
			local lv = cargoLower(value)
			test = function(v) return cargoLower(v) ~= lv end
		else
			error('Recipes (Cargo émulé) : opérateur non géré : ' .. op)
		end
		return function(row)
			local found = false
			for _, v in ipairs(values(row)) do
				if v ~= nil and test(v) then
					found = true
					break
				end
			end
			return found ~= negate
		end
	end
	local function factor()
		if peek() == '(' then
			take()
			local f = expr()
			take(')')
			return f
		end
		return comparison()
	end
	local function term()
		local f = factor()
		while peek() == 'AND' do
			take()
			local a, b = f, factor()
			f = function(row) return a(row) and b(row) end
		end
		return f
	end
	expr = function()
		local f = term()
		while peek() == 'OR' do
			take()
			local a, b = f, term()
			f = function(row) return a(row) or b(row) end
		end
		return f
	end
	while peek() == 'AND' do -- criStr peut commencer par « AND historical IS NULL »
		take()
	end
	if not peek() then
		return function() return true end
	end
	local f = expr()
	if peek() then
		error('Recipes (Cargo émulé) : fin de clause where non comprise : ' .. where)
	end
	return f
end

local function cargoFields(list)
	local fields = {}
	for _, f in ipairs(mw.text.split(list or '', ',')) do
		f = trim(f)
		if f ~= '' then
			fields[#fields + 1] = f
		end
	end
	return fields
end

local function cargoQuery(fieldList, opts)
	opts = opts or {}
	local match = cargoCompile(opts.where)
	local rows = {}
	local seen = {}
	local groupBy = opts.groupBy and cargoFields(opts.groupBy)
	for _, row in ipairs(cargoLoadRows()) do
		if match(row) then
			local keep = true
			if groupBy then
				local key = {}
				for j, f in ipairs(groupBy) do
					local v = row[f]
					key[j] = type(v) == 'table' and table.concat(v, '^') or tostring(v)
				end
				key = table.concat(key, '\1')
				keep = not seen[key]
				seen[key] = true
			end
			if keep then
				rows[#rows + 1] = row
			end
		end
	end
	if opts.orderBy then
		local order = {}
		for _, part in ipairs(cargoFields(opts.orderBy)) do
			local f, dir = part:match('^(%S+)%s*(%a*)$')
			order[#order + 1] = {f, (dir or ''):upper() == 'DESC'}
		end
		table.sort(rows, function(a, b)
			for _, o in ipairs(order) do
				local x, y = a[o[1]], b[o[1]]
				x = x == nil and '' or cargoLower(type(x) == 'table' and table.concat(x, '^') or x)
				y = y == nil and '' or cargoLower(type(y) == 'table' and table.concat(y, '^') or y)
				if x ~= y then
					if o[2] then
						return x > y
					end
					return x < y
				end
			end
			return a._i < b._i
		end)
	end
	local limit = tonumber(opts.limit) or 100
	local fields = cargoFields(fieldList)
	local result = {}
	for i = 1, math.min(limit, #rows) do
		local out = {}
		for _, f in ipairs(fields) do
			out[f] = rows[i][f]
		end
		result[i] = out
	end
	return result
end
-----------------------------------------------------------------

