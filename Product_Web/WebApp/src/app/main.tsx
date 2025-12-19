import { createRoot } from 'react-dom/client'
import { App } from './App'
// Global styles
import '../main.css'
import 'simplebar-react/dist/simplebar.min.css'

// Fonts
import '@fontsource/roboto/300.css'
import '@fontsource/roboto/400.css'
import '@fontsource/roboto/500.css'
import '@fontsource/roboto/700.css'

// i18n configuration
import '@shared/lib/i18n'
import 'react-toggle/style.css'
// Performance monitoring
if (import.meta.env.VITE_ENABLE_PERFORMANCE_MONITORING === 'true') {
  import('@shared/utils/performance').then(({ reportWebVitals }) => {
    // Use the enhanced Web Vitals reporter with Sentry integration and thresholds
    reportWebVitals()
  })
}

// Sentry initialization
if (import.meta.env.VITE_ENABLE_SENTRY === 'true') {
  import('@shared/lib/sentry').then(({ initializeSentry }) => {
    initializeSentry()
  })
}

const container = document.getElementById('root')
if (!container) {
  throw new Error(
    'Root element not found. Make sure there is a div with id="root" in your HTML.'
  )
}

const root = createRoot(container)

root.render(<App />)
