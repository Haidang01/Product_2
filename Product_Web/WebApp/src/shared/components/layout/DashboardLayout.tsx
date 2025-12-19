import { Outlet, Navigate } from 'react-router-dom'
import { Box } from '@mui/material'
import { useState, useRef, useMemo } from 'react'
import { Header } from './Header'
import DrawerComponent from './Drawer'
import { useSettingStore } from '@/app/store'
import { useAuthStore } from '@/app/store/authStore'

export function DashboardLayout() {
  const { drawerOpen, toggleLayout } = useSettingStore()
  const { isAuthenticated } = useAuthStore()
  const transitionDuration = '0.5s'
  const [, setIsFullscreen] = useState(false)
  const layoutRef = useRef<HTMLDivElement>(null)
  const layoutStyles = {
    display: 'flex',
    backgroundColor: 'background.default',
    minHeight: 'calc(100vh - 36px)',
  }
  const { drawerWidth, mainContentWidth } = useMemo(() => {
    const drawerWidth = drawerOpen ? 280 : 75
    return {
      drawerWidth,
      mainContentWidth: `calc(100% - ${drawerWidth}px)`,
    }
  }, [drawerOpen])
  // Check authentication on mount
  // useEffect(() => {
  //   const checkAuth = () => {
  //     const data = useAuthStore.getState()

  //     // If no token found, the user should be redirected to login
  //     if (!token && !isAuthenticated) {
  //       setIsCheckingAuth(false)
  //       return
  //     }

  //     setIsCheckingAuth(false)
  //   }

  //   checkAuth()
  // }, [isAuthenticated])

  // Show loading while checking authentication
  // if (isCheckingAuth) {
  //   return (
  //     <Box
  //       sx={{
  //         display: 'flex',
  //         justifyContent: 'center',
  //         alignItems: 'center',
  //         height: '100vh',
  //       }}
  //     >
  //       <CircularProgress />
  //     </Box>
  //   )
  // }

  // Check if user is authenticated
  const { token } = useAuthStore.getState()
  if (!token && !isAuthenticated) {
    // Redirect to login if no token and not authenticated
    return <Navigate to='/auth/login' replace />
  }

  const handleDrawerToggle = () => {
    toggleLayout(false)
  }

  const toggleFullscreen = () => {
    if (!document.fullscreenElement) {
      layoutRef.current?.requestFullscreen()
      setIsFullscreen(true)
    } else {
      document.exitFullscreen?.()
      setIsFullscreen(false)
    }
  }

  const drawerStyles = {
    width: drawerWidth,
    transition: transitionDuration,
  }

  const mainContentStyles = {
    width: mainContentWidth,
    flexGrow: 1,
    minHeight: 'calc(100vh - 40px)',
    transition: `width ${transitionDuration} ease`,
    pt: 10,
    px: 5,
  }

  return (
    <Box ref={layoutRef} sx={layoutStyles}>
      {/* Header */}
      <Header
        drawerOpen={drawerOpen}
        toggleDrawer={() => toggleLayout(!drawerOpen)}
        mainContentWidth={mainContentWidth}
        transitionDuration={transitionDuration}
        toggleFullscreen={toggleFullscreen}
      />

      {/* Drawer */}
      <Box sx={drawerStyles}>
        <DrawerComponent
          drawerOpen={drawerOpen}
          toggleDrawer={handleDrawerToggle}
          drawerWidth={drawerWidth}
          transitionDuration={transitionDuration}
        />
      </Box>

      {/* Main Content */}
      <Box component='main' sx={mainContentStyles}>
        <Outlet />
      </Box>
    </Box>
  )
}
