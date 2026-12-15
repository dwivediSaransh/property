# Accessibility and interaction requirements

Target WCAG 2.2 AA in web. Internal primary/touch control target 44x44 CSS px or RN dp (stricter than the WCAG 2.2 AA minimum target size criterion in many cases); focus ring >=2px and highly contrasted. Form labels outside placeholders, inline error and accessible summary, `aria-describedby`. Keyboard cycle in overlays, Escape close, focus returns to trigger. Responsive zoom 200%, text resize 200%, no keyboard-trap; skip link, landmarks, descriptive heading order. Color never sole means. Map screen needs fully equivalent list view; any drag action must have button/tap alternative. Motion reduced when `prefers-reduced-motion`. QA includes axe, Playwright keyboard, TalkBack/VoiceOver manual review; code screenshots are not accessibility proof.

**Reference:** https://www.w3.org/TR/WCAG22/ (target size 2.5.8, focus not obscured 2.4.11, dragging alternatives 2.5.7).
