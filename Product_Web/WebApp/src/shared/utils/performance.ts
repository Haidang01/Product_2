import { ReportHandler } from 'web-vitals'
import * as Sentry from '@sentry/react'

/**
 * Web Vitals measurement thresholds
 * Based on Google recommendations
 */
export const VITALS_THRESHOLDS = {
  CLS: { good: 0.1, poor: 0.25 }, // Cumulative Layout Shift
  FID: { good: 100, poor: 300 }, // First Input Delay (ms)
  LCP: { good: 2500, poor: 4000 }, // Largest Contentful Paint (ms)
  FCP: { good: 1800, poor: 3000 }, // First Contentful Paint (ms)
  TTFB: { good: 800, poor: 1800 }, // Time To First Byte (ms)
  INP: { good: 200, poor: 500 }, // Interaction to Next Paint (ms)
}

/**
 * Get the score rating for a web vital
 */
export function getVitalRating(
  name: keyof typeof VITALS_THRESHOLDS,
  value: number
): 'good' | 'needs-improvement' | 'poor' {
  const threshold = VITALS_THRESHOLDS[name]
  if (!threshold) return 'needs-improvement'

  if (value <= threshold.good) return 'good'
  if (value <= threshold.poor) return 'needs-improvement'
  return 'poor'
}

/**
 * Default handler for web vitals
 * Formats and reports vitals to Sentry and console
 */
export function reportWebVitals(onPerfEntry?: ReportHandler) {
  // Use provided handler if available
  if (onPerfEntry && typeof onPerfEntry === 'function') {
    import('web-vitals').then(
      ({ getCLS, getFID, getFCP, getLCP, getTTFB, getINP }) => {
        getCLS(onPerfEntry)
        getFID(onPerfEntry)
        getFCP(onPerfEntry)
        getLCP(onPerfEntry)
        getTTFB(onPerfEntry)

        // INP is still experimental but valuable
        if ('getINP' in window.performance) {
          getINP(onPerfEntry)
        }
      }
    )
    return
  }

  // Default implementation that reports to Sentry and console
  import('web-vitals').then(webVitals => {
    const { getFCP, getLCP, getTTFB, getINP } = webVitals

    const vitalsHandler = (metric: {
      name: string
      value: number
      id: string
      delta: number
      entries?: any[]
      navigationType?: string
    }) => {
      const { name, value, id, delta } = metric
      const roundedValue = Math.round(value * 100) / 100
      const roundedDelta = Math.round(delta * 100) / 100
      const rating = getVitalRating(
        name as keyof typeof VITALS_THRESHOLDS,
        value
      )

      // Send to Sentry when available
      if (typeof Sentry !== 'undefined' && Sentry.captureMessage) {
        Sentry.captureMessage(`Web Vitals: ${name}`, {
          level: rating === 'poor' ? 'warning' : 'info',
          tags: {
            metric: name,
            id: id,
            rating,
          },
          extra: {
            value: roundedValue,
            delta: roundedDelta,
          },
        })

        // Add as custom measurement
        Sentry.addMeasurement(name, roundedValue, rating)
      }

      // Always log to console in development
      if (import.meta.env.MODE === 'development') {
        const style =
          rating === 'good'
            ? 'color: green; font-weight: bold;'
            : rating === 'poor'
              ? 'color: red; font-weight: bold;'
              : 'color: orange; font-weight: bold;'

        console.log(`%cWeb Vitals: ${name}`, style, {
          value: roundedValue,
          delta: roundedDelta,
          rating,
          id,
        })
      }
    }

    // Register all vitals with try/catch để tránh lỗi nếu một API không có sẵn
    try {
      if (getFCP) getFCP(vitalsHandler)
    } catch (e) {
      console.error('Error registering FCP metric', e)
    }

    try {
      if (getLCP) getLCP(vitalsHandler)
    } catch (e) {
      console.error('Error registering LCP metric', e)
    }

    try {
      if (getTTFB) getTTFB(vitalsHandler)
    } catch (e) {
      console.error('Error registering TTFB metric', e)
    }

    try {
      if (getINP) getINP(vitalsHandler)
    } catch (e) {
      console.error('Error registering INP metric', e)
    }
  })
}

/**
 * Track custom performance metrics
 * @param name Metric name
 * @param value Metric value
 * @param tags Optional tags
 */
export function trackPerformance(
  name: string,
  value: number,
  tags?: Record<string, string>
) {
  if (typeof Sentry !== 'undefined') {
    Sentry.addMeasurement(name, value, 'needs-improvement')

    // Log as breadcrumb for context
    Sentry.addBreadcrumb({
      category: 'performance',
      message: `Custom performance metric: ${name}`,
      data: {
        value,
        ...tags,
      },
      level: 'info',
    })
  }

  // Log to console in development
  if (import.meta.env.MODE === 'development') {
    console.log(`Performance: ${name}`, { value, ...tags })
  }
}

/**
 * Track component render time
 * @param componentName Name of the component
 * @param renderTime Render time in ms
 */
export function trackComponentRender(
  componentName: string,
  renderTime: number
) {
  trackPerformance(`component_render.${componentName}`, renderTime, {
    component: componentName,
  })
}

import { useEffect } from 'react'

/**
 * Utility hook for measuring component render time
 */
export function useRenderTime(componentName: string) {
  const startTime = performance.now()

  useEffect(() => {
    const endTime = performance.now()
    trackComponentRender(componentName, endTime - startTime)
  }, [componentName])
}
