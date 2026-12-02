// Tokens de Stack-Five para Tailwind CSS v3/v4 (theme.extend)
// Fuente: design/tokens.json · Figma "Stack-Five · Web"

const colors = {
  ink: { 900: "#040D43", 800: "#0A165E" },
  primary: { 600: "#2B4DFF", 500: "#4C6BFF", 700: "#1F3BD6" },
  violet: { 500: "#6E4BFF", 400: "#A855F7" },
  surface: { 0: "#FFFFFF", 50: "#F5F6FA" },
  border: { 200: "#E4E7F0" },
  text: { 900: "#0B1020", 500: "#585B6F", 300: "#9AA0B5" },
  success: { 500: "#22C55E" },
  danger: { 500: "#DC2626" }
};

module.exports = {
  theme: {
    extend: {
      colors,
      fontFamily: {
        heading: ["Sora", "system-ui", "sans-serif"],
        body: ["Figtree", "system-ui", "sans-serif"]
      },
      fontSize: {
        display: ["64px", { lineHeight: "68px", letterSpacing: "-0.02em", fontWeight: "700" }],
        h1: ["48px", { lineHeight: "56px", letterSpacing: "-0.015em", fontWeight: "700" }],
        h2: ["36px", { lineHeight: "44px", letterSpacing: "-0.01em", fontWeight: "600" }],
        h3: ["24px", { lineHeight: "32px", letterSpacing: "-0.005em", fontWeight: "600" }],
        "body-l": ["18px", { lineHeight: "30px" }],
        body: ["16px", { lineHeight: "26px" }],
        small: ["14px", { lineHeight: "22px" }],
        caption: ["12px", { lineHeight: "18px", letterSpacing: "0.02em", fontWeight: "500" }],
        label: ["13px", { lineHeight: "18px", letterSpacing: "0.04em", fontWeight: "600" }]
      },
      borderRadius: {
        card: "16px",
        input: "10px",
        button: "10px",
        band: "24px"
      },
      maxWidth: {
        container: "1200px",
        "container-tablet": "688px",
        "container-mobile": "342px"
      }
    }
  }
};
