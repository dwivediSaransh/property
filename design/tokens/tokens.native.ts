// Reference tokens; integrate into React Native theme provider after confirming app structure.
export const theme = {
  "colors": {
    "ink": "#17312D",
    "inkMuted": "#516560",
    "brand900": "#123E34",
    "brand700": "#17614F",
    "brand600": "#18735A",
    "brand050": "#EBF4F0",
    "terracotta700": "#8C4F2E",
    "terracotta050": "#FCF0E9",
    "cream": "#FAF8F3",
    "paper": "#FFFFFF",
    "line": "#DCE4DE",
    "gray050": "#F3F5F2",
    "gray700": "#3D4E48",
    "success700": "#1B674F",
    "warning700": "#835400",
    "warning050": "#FFF5DB",
    "danger700": "#A12B30",
    "danger050": "#FFF0F0",
    "info700": "#255C9A",
    "info050": "#EEF6FF",
    "neutral050": "#F4F5F3",
    "unavailable": "#5F6871"
  },
  "semantic": {
    "background": "#FAF8F3",
    "surface": "#FFFFFF",
    "surfaceSubtle": "#F3F5F2",
    "text": "#17312D",
    "textSecondary": "#516560",
    "border": "#DCE4DE",
    "actionPrimary": "#17614F",
    "actionPrimaryHover": "#123E34",
    "actionText": "#FFFFFF",
    "focus": "#255C9A",
    "link": "#17614F",
    "premium": "#8C4F2E",
    "success": "#1B674F",
    "warning": "#835400",
    "danger": "#A12B30",
    "info": "#255C9A",
    "unknown": "#5F6871"
  },
  "space": {
    "0": 0,
    "1": 4,
    "2": 8,
    "3": 12,
    "4": 16,
    "5": 20,
    "6": 24,
    "8": 32,
    "10": 40,
    "12": 48,
    "16": 64,
    "20": 80
  },
  "radius": {
    "xs": 4,
    "sm": 8,
    "md": 12,
    "lg": 16,
    "xl": 24,
    "pill": 999
  },
  "type": {
    "family": "system-ui, -apple-system, Segoe UI, Arial, sans-serif",
    "size": {
      "xs": 12,
      "sm": 14,
      "md": 16,
      "lg": 18,
      "xl": 22,
      "2xl": 28,
      "3xl": 36,
      "4xl": 44
    },
    "lineHeight": {
      "dense": 1.25,
      "body": 1.5,
      "relaxed": 1.65
    },
    "weight": {
      "regular": 400,
      "medium": 500,
      "semibold": 600,
      "bold": 700
    }
  },
  "layout": {
    "maxContent": 1280,
    "maxArticle": 820,
    "headerH": 76,
    "mobileHeaderH": 60,
    "bottomNavH": 68,
    "sidebarW": 280,
    "filterRailW": 304,
    "mapMinH": 420,
    "inputH": 48,
    "buttonH": 44,
    "touchTargetMin": 44,
    "pageGutterMobile": 16,
    "pageGutterDesktop": 32
  }
} as const;

// V5.3 approved stakeholder palette; avoid creating ad-hoc color literals.
export const approvedPalette = Object.freeze({ primary: "#17614F", primaryCanvas: "#FAF8F3", secondaryInk: "#17312D", secondarySurface: "#EBF4F0" } as const);
