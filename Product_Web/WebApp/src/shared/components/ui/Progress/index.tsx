import {
  LinearProgress,
  Box,
  LinearProgressProps,
  useTheme,
} from '@mui/material'
import { forwardRef, ForwardedRef, CSSProperties } from 'react'

export type ProgressProps = {
  value?: number
  showRail?: boolean
  isIndeterminate?: boolean
  color?: LinearProgressProps['color']
  animationDuration?: CSSProperties['animationDuration']
  className?: string
  style?: CSSProperties
  rootProps?: Record<string, any>
}

const Progress = forwardRef(function Progress(
  {
    value = 0,
    showRail = true,
    isIndeterminate = false,
    color = 'primary',
    className,
    style = {},
    animationDuration = '0.3s',
    rootProps = {},
  }: ProgressProps,
  ref: ForwardedRef<HTMLDivElement>
) {
  const theme = useTheme()

  return (
    <Box {...rootProps} className={className} sx={{ width: '100%', ...style }}>
      <LinearProgress
        ref={ref}
        color={color}
        variant={isIndeterminate ? 'indeterminate' : 'determinate'}
        value={isIndeterminate ? undefined : value}
        sx={{
          height: 8,
          borderRadius: 4,
          backgroundColor: showRail ? theme.palette.grey[200] : 'transparent',
          [`& .MuiLinearProgress-bar`]: {
            borderRadius: 4,
            transition: `width ${animationDuration} ease-out`,
          },
        }}
      />
    </Box>
  )
})

export { Progress }
