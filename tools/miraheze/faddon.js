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

/* Sons ({{Sound}}) : bouton haut-parleur comme sur le Fandom (gadget « sound » du wiki Terraria), sans le lecteur de
   TimedMediaHandler. Le fichier est joué directement (source de la balise audio). */
mw.hook('wikipage.content').add(function ($content) {
	var current = null;
	$content.find('.sound').each(function () {
		var $s = $(this);
		var src = $s.find('audio source').attr('src') || $s.find('audio').attr('src') || $s.find('audio').attr('data-mwprovider-src');
		if (!src) { return; }
		$s.addClass('faddon-sound').attr('title', 'Click to play');
		var audio = new Audio(src);
		audio.preload = 'none';
		audio.addEventListener('ended', function () { $s.removeClass('sound-playing').attr('title', 'Click to play'); });
		$s.on('click', function (e) {
			if (e.target.tagName === 'A' && !$(e.target).closest('.mw-default-size, [typeof^="mw:File"]').length) { return; }
			e.preventDefault();
			if (!audio.paused) {
				audio.pause(); audio.currentTime = 0;
				$s.removeClass('sound-playing').attr('title', 'Click to play');
				return;
			}
			if (current && current !== audio) { current.pause(); current.currentTime = 0; $('.sound-playing').removeClass('sound-playing'); }
			current = audio;
			audio.play();
			$s.addClass('sound-playing').attr('title', 'Click to stop');
		});
	});
});

/* Favicon as a data URI (filled in by the export): files of this private wiki go through img_auth, which Firefox does
   not always reload for the tab icon. */
$(function () {
	$('link[rel~="icon"]').remove();
	$('<link rel="icon" type="image/png">').attr('href', '{{FADDON:favicon}}').appendTo('head');
});

/* Infobox image wider than the infobox (Mars Bars: 360 px in a 266 px box): the infobox grows to show it whole,
   up to 600 px; smaller images and other infoboxes keep their width. */
mw.hook('wikipage.content').add(function ($content) {
	$content.find('.infobox').each(function () {
		var box = this, extra = 0;
		$(box).find('.section.images').each(function () {
			extra = Math.max(extra, this.scrollWidth - this.clientWidth);
		});
		if (extra > 0) {
			box.style.width = Math.min(box.offsetWidth + extra + 8, 600, $(box).parent().width()) + 'px';
			box.style.maxWidth = 'none';
		}
	});
});
