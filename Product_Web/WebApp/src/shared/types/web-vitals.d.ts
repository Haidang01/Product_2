// Type definitions for web-vitals
declare module 'web-vitals' {
  export interface WebVitalsMetric {
    name: 'CLS' | 'FID' | 'LCP' | 'FCP' | 'TTFB' | 'INP'
    value: number
    delta: number
    id: string
    entries: PerformanceEntry[]
  }

  export type ReportHandler = (metric: WebVitalsMetric) => void

  export function getCLS(reportHandler: ReportHandler): void
  export function getFID(reportHandler: ReportHandler): void
  export function getLCP(reportHandler: ReportHandler): void
  export function getFCP(reportHandler: ReportHandler): void
  export function getTTFB(reportHandler: ReportHandler): void
  export function getINP(reportHandler: ReportHandler): void
}
