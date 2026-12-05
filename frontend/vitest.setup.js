import '@testing-library/jest-dom/vitest'

// jsdom no implementa scrollTo ni scrollIntoView; los usamos en ScrollToTop.
window.scrollTo = () => {}
Element.prototype.scrollIntoView = () => {}
