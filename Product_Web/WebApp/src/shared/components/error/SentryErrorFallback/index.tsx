import { useState } from 'react'
import * as Sentry from '@sentry/react'

interface ErrorFallbackProps {
  error: Error
  componentStack?: string
  resetError: () => void
}

/**
 * Enhanced error fallback component with Sentry integration
 * Features:
 * - Accessible error presentation
 * - Sentry event capture with user feedback
 * - Option to report and continue
 */
export function SentryErrorFallback({
  error,
  componentStack,
  resetError,
}: ErrorFallbackProps) {
  const [userFeedback, setUserFeedback] = useState('')
  const [feedbackSent, setFeedbackSent] = useState(false)
  const [userEmail, setUserEmail] = useState('')

  // Triggered when user submits feedback about the error
  const handleSubmitFeedback = () => {
    // Capture user feedback for this error
    Sentry.captureUserFeedback({
      event_id: Sentry.lastEventId(),
      name: 'Error Feedback',
      email: userEmail || 'anonymous@example.com',
      comments: userFeedback,
    })

    setFeedbackSent(true)
  }

  return (
    <div
      role='alert'
      aria-live='assertive'
      className='error-boundary-fallback'
      style={{
        padding: '20px',
        margin: '20px',
        borderRadius: '8px',
        backgroundColor: '#FEF2F2',
        border: '1px solid #FCA5A5',
        color: '#7F1D1D',
      }}
    >
      <h2 id='error-title' style={{ marginTop: 0 }}>
        Something went wrong
      </h2>

      <div aria-labelledby='error-title'>
        <p>
          We're sorry, but an error occurred while trying to display this
          content.
        </p>

        <div
          style={{
            backgroundColor: '#F3F4F6',
            padding: '12px',
            borderRadius: '4px',
            fontFamily: 'monospace',
            marginBottom: '16px',
            overflowX: 'auto',
          }}
        >
          <strong>Error:</strong> {error.message}
          {componentStack && (
            <>
              <br />
              <strong>Component:</strong>{' '}
              {componentStack.split('\n')[1]?.trim()}
            </>
          )}
        </div>

        {!feedbackSent ? (
          <div>
            <h3>Help us fix this</h3>
            <p>Please tell us what you were doing when this error occurred:</p>

            <div style={{ marginBottom: '12px' }}>
              <label
                htmlFor='user-email'
                style={{ display: 'block', marginBottom: '4px' }}
              >
                Email (optional):
              </label>
              <input
                id='user-email'
                type='email'
                value={userEmail}
                onChange={e => setUserEmail(e.target.value)}
                placeholder='your@email.com'
                style={{
                  width: '100%',
                  padding: '8px',
                  borderRadius: '4px',
                  border: '1px solid #D1D5DB',
                }}
              />
            </div>

            <div style={{ marginBottom: '12px' }}>
              <label
                htmlFor='user-feedback'
                style={{ display: 'block', marginBottom: '4px' }}
              >
                What happened?
              </label>
              <textarea
                id='user-feedback'
                value={userFeedback}
                onChange={e => setUserFeedback(e.target.value)}
                placeholder='I was trying to...'
                rows={4}
                style={{
                  width: '100%',
                  padding: '8px',
                  borderRadius: '4px',
                  border: '1px solid #D1D5DB',
                }}
              />
            </div>

            <div style={{ display: 'flex', gap: '12px' }}>
              <button
                onClick={handleSubmitFeedback}
                style={{
                  backgroundColor: '#2563EB',
                  color: 'white',
                  border: 'none',
                  borderRadius: '4px',
                  padding: '8px 16px',
                  cursor: 'pointer',
                }}
              >
                Send feedback
              </button>

              <button
                onClick={resetError}
                style={{
                  backgroundColor: 'transparent',
                  border: '1px solid #6B7280',
                  borderRadius: '4px',
                  padding: '8px 16px',
                  cursor: 'pointer',
                }}
              >
                Try again
              </button>
            </div>
          </div>
        ) : (
          <div>
            <p>Thank you for your feedback. We'll work on fixing this issue.</p>
            <button
              onClick={resetError}
              style={{
                backgroundColor: '#2563EB',
                color: 'white',
                border: 'none',
                borderRadius: '4px',
                padding: '8px 16px',
                cursor: 'pointer',
                marginTop: '12px',
              }}
            >
              Continue
            </button>
          </div>
        )}
      </div>
    </div>
  )
}
