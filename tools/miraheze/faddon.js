/* ===================================================================================================
   Calamity Faddon Wiki — added after the Fandom JS by tools/miraheze_export.py (mod repository).
   Mode switch: show the values of both modes, or only Full Fandom, or only Calamity++ ({{mode}}).
   Written for this wiki (with AI assistance).
   =================================================================================================== */
$(function () {
	var KEY = 'faddon-mode';
	var modes = ['both', 'fandom', 'plus'];
	var labels = { both: 'Modes: both', fandom: 'Mode: Full Fandom', plus: 'Mode: Calamity++' };
	var current;
	try { current = localStorage.getItem(KEY); } catch (e) { current = null; }
	if (modes.indexOf(current) < 0) current = 'both';

	function apply(mode) {
		document.body.classList.remove('faddon-mode-fandom', 'faddon-mode-plus');
		if (mode !== 'both') document.body.classList.add('faddon-mode-' + mode);
		$('#faddon-mode-switch a').text(labels[mode]);
	}

	mw.loader.using('mediawiki.util').then(function () {
		var link = mw.util.addPortletLink('p-navigation', '#', labels[current], 'faddon-mode-switch',
			'Show the values of both modes, or only one');
		$(link).on('click', function (e) {
			e.preventDefault();
			current = modes[(modes.indexOf(current) + 1) % modes.length];
			try { localStorage.setItem(KEY, current); } catch (err) { /* private browsing */ }
			apply(current);
		});
		apply(current);
	});
});
