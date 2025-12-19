import React, { useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import {
  Box,
  Drawer,
  List,
  ListItem,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Collapse,
  Typography,
  useTheme,
  alpha,
  IconButton,
} from '@mui/material'
import {
  ExpandLess,
  ExpandMore,
  ChevronLeft,
  ChevronRight,
} from '@mui/icons-material'
import { useMenuData } from './menuData'
import { MenuItem } from '@/shared/types'

interface SidebarProps {
  open: boolean
  onClose: () => void
  variant?: 'permanent' | 'persistent' | 'temporary'
  width?: number
  collapsed?: boolean
  hoverExpanded?: boolean
}

const DRAWER_WIDTH = 280
const COLLAPSED_WIDTH = 60 // Điều chỉnh lại để phù hợp với padding

const Sidebar: React.FC<SidebarProps> = ({
  open,
  onClose,
  variant = 'permanent',
  width = DRAWER_WIDTH,
  collapsed: externalCollapsed = false,
  hoverExpanded = false,
}) => {
  const theme = useTheme()
  const location = useLocation()
  const navigate = useNavigate()
  const menuData = useMenuData()

  // Debug logging for menuData
  console.log('🎯 Sidebar menuData length:', menuData.length)
  console.log('🎯 Sidebar menuData items:', menuData.map(item => item.id))
  const [internalCollapsed, setInternalCollapsed] = useState(false)
  const [expandedItems, setExpandedItems] = useState<string[]>([])
  const [showScrollbar, setShowScrollbar] = useState(false)
  const [scrollTimeout, setScrollTimeout] = useState<NodeJS.Timeout | null>(
    null
  )

  // Use external collapsed state if provided, otherwise use internal state
  const collapsed = externalCollapsed || internalCollapsed

  const drawerWidth = collapsed && !hoverExpanded ? COLLAPSED_WIDTH : width
  const isEffectivelyCollapsed = collapsed && !hoverExpanded

  const handleToggleExpand = (itemId: string) => {
    setExpandedItems(prev =>
      prev.includes(itemId)
        ? prev.filter(id => id !== itemId)
        : [...prev, itemId]
    )
  }

  const handleNavigate = (route: string) => {
    navigate(route)
    if (variant === 'temporary') {
      onClose()
    }
  }

  const isActive = (route: string) => {
    return (
      location.pathname === route || location.pathname.startsWith(route + '/')
    )
  }

  const isParentActive = (
    children: MenuItem[],
    isExpanded: boolean,
    isEffectivelyCollapsed: boolean
  ) => {
    // Nếu sidebar đóng (collapsed) và có submenu active -> cha active
    if (
      isEffectivelyCollapsed &&
      children.some(child => isActive(child.route))
    ) {
      return true
    }

    // Nếu sidebar mở nhưng submenu đang collapse và có submenu active -> cha active
    if (
      !isEffectivelyCollapsed &&
      !isExpanded &&
      children.some(child => isActive(child.route))
    ) {
      return true
    }

    // Nếu sidebar mở và submenu đang expand -> cha không active
    return false
  }

  const handleToggleCollapse = () => {
    // Only allow toggling internal collapsed state if no external collapsed prop is provided
    if (!externalCollapsed) {
      setInternalCollapsed(!internalCollapsed)
    }
  }

  // Handlers for scrollbar auto-hide
  const handleScrollAreaMouseEnter = () => {
    if (scrollTimeout) {
      clearTimeout(scrollTimeout)
      setScrollTimeout(null)
    }
    setShowScrollbar(true)
  }

  const handleScrollAreaMouseLeave = () => {
    const timeout = setTimeout(() => {
      setShowScrollbar(false)
    }, 1000) // Ẩn sau 2 giây
    setScrollTimeout(timeout)
  }
  const filteredMenuData = menuData.filter(() => {
    return true
    // if (item.hasPermission === false) return false
    // if (item.children) {
    //   const filteredChildren = item.children.filter(
    //     child => child.hasPermission !== false
    //   )
    //   return filteredChildren.length > 0
    // }
    // return true
  })

  const renderMenuItem = (item: MenuItem, level = 0) => {
    const hasChildren = item.children && item.children.length > 0
    const isExpanded = expandedItems.includes(item.id)
    const itemIsActive = isActive(item.route)
    const parentIsActive = hasChildren
      ? isParentActive(item.children || [], isExpanded, isEffectivelyCollapsed)
      : false

    // Filter children based on permissions
    const filteredChildren =
      item.children?.filter(child => child.hasPermission !== false) || []

    if (hasChildren && filteredChildren.length === 0) {
      return null // Don't render parent if no children have permission
    }

    const handleClick = () => {
      if (hasChildren) {
        handleToggleExpand(item.id)
      } else {
        handleNavigate(item.route)
      }
    }

    const listItemSx = {
      display: 'block',
      px: 0.5, // Giảm padding horizontal
      py: isEffectivelyCollapsed ? 0.5 : 0.25, // Tăng padding vertical khi collapsed
      pl:
        level > 0
          ? isEffectivelyCollapsed
            ? 0.5 // Giảm padding left cho submenu khi collapsed
            : 1.5 + level * 1.5
          : isEffectivelyCollapsed
            ? 0.5 // Giảm padding left cho menu chính khi collapsed
            : 1,
    }

    const listItemButtonSx = {
      minHeight: isEffectivelyCollapsed ? 48 : 44, // Giảm height về 48
      width: isEffectivelyCollapsed ? 48 : 'auto', // Cố định width 48px khi collapsed
      justifyContent: isEffectivelyCollapsed ? 'center' : 'initial', // Center khi collapsed, initial khi mở
      borderRadius: 1, // Thêm lại border radius
      mx: isEffectivelyCollapsed ? 'auto' : 0.25, // Center button trong container
      display: 'flex',
      alignItems: 'center',
      bgcolor:
        itemIsActive || parentIsActive
          ? alpha(theme.palette.primary.main, 0.12)
          : 'transparent',
      color:
        itemIsActive || parentIsActive
          ? theme.palette.primary.main
          : theme.palette.text.primary,
      '&:hover': {
        bgcolor: alpha(theme.palette.primary.main, 0.08),
        color: theme.palette.primary.main,
      },
      // Style cho menu cha active khi sidebar mở
      ...(level === 0 &&
        (itemIsActive || parentIsActive) &&
        !isEffectivelyCollapsed && {
        borderLeft: `3px solid ${theme.palette.primary.main}`,
      }),
      // Style cho submenu active
      ...(level > 0 &&
        itemIsActive && {
        bgcolor: alpha(theme.palette.primary.main, 0.16),
        borderLeft: `3px solid ${theme.palette.primary.main}`,
        color: theme.palette.primary.main,
        fontWeight: 600,
      }),
      // Style cho submenu không active - nền trắng, chữ đen, border left nhạt
      ...(level > 0 &&
        !itemIsActive && {
        bgcolor: 'white',
        color: theme.palette.text.primary,
        borderLeft: `3px solid ${alpha(theme.palette.primary.main, 0.1)}`,
      }),
    }

    const listItemIconSx = {
      minWidth: 0,
      mr: isEffectivelyCollapsed ? 0 : 2,
      justifyContent: 'center',
      color: 'inherit',
      '& svg': {
        fontSize: isEffectivelyCollapsed ? '1.2rem' : '1.25rem', // Giảm lại icon size
      },
    }

    const listItemTextSx = {
      opacity: isEffectivelyCollapsed ? 0 : 1,
      ml: isEffectivelyCollapsed ? 0 : 0, // Loại bỏ margin left
      '& .MuiListItemText-primary': {
        fontSize: '0.825rem',
        fontWeight: itemIsActive || parentIsActive ? 600 : 400,
        lineHeight: 1.3,
      },
    }

    return (
      <React.Fragment key={item.id}>
        <ListItem sx={listItemSx} disablePadding>
          <ListItemButton sx={listItemButtonSx} onClick={handleClick}>
            <ListItemIcon sx={listItemIconSx}>{item.icon}</ListItemIcon>
            {!isEffectivelyCollapsed && (
              <>
                <ListItemText primary={item.label} sx={listItemTextSx} />
                {hasChildren && (isExpanded ? <ExpandLess /> : <ExpandMore />)}
              </>
            )}
          </ListItemButton>
        </ListItem>
        {hasChildren && !isEffectivelyCollapsed && (
          <Collapse
            in={isExpanded}
            timeout={{
              enter: 400, // Chậm lại animation khi mở
              exit: 300, // Chậm lại animation khi đóng
            }}
            easing={{
              enter: theme.transitions.easing.easeOut,
              exit: theme.transitions.easing.easeIn,
            }}
            unmountOnExit
          >
            <List component='div' disablePadding>
              {filteredChildren.map(childItem =>
                renderMenuItem(childItem, level + 1)
              )}
            </List>
          </Collapse>
        )}
      </React.Fragment>
    )
  }

  const drawerContent = (
    <Box sx={{ display: 'flex', flexDirection: 'column', height: '100%' }}>
      {/* Header */}
      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: isEffectivelyCollapsed ? 'center' : 'space-between',
          p: isEffectivelyCollapsed ? 1 : 1.5,
          minHeight: isEffectivelyCollapsed ? 56 : 60,
          borderBottom: `1px solid ${theme.palette.divider}`,
          bgcolor: theme.palette.primary.main, // Sử dụng màu primary của theme
          color: 'white', // Chữ màu trắng để tương phản
        }}
      >
        {!isEffectivelyCollapsed && (
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            {/* Logo/Icon ứng dụng */}
            <Box
              sx={{
                width: 32,
                height: 32,
                borderRadius: 1,
                bgcolor: 'rgba(255, 255, 255, 0.2)',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '1.2rem',
                fontWeight: 'bold',
                color: 'white',
              }}
            >
              HD
            </Box>
            <Typography
              variant='h6'
              sx={{
                fontWeight: 600,
                color: 'white',
                fontSize: '1rem',
              }}
            >
              Product
            </Typography>
          </Box>
        )}

        {/* Icon thu gọn khi collapsed */}
        {isEffectivelyCollapsed && (
          <Box
            sx={{
              width: 32,
              height: 32,
              borderRadius: 1,
              bgcolor: 'rgba(255, 255, 255, 0.2)',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              fontSize: '1rem',
              fontWeight: 'bold',
              color: 'white',
            }}
          >
            HD
          </Box>
        )}

        <IconButton
          onClick={handleToggleCollapse}
          size='small'
          sx={{
            color: 'white',
            p: 0.5,
            '&:hover': {
              bgcolor: 'rgba(255, 255, 255, 0.1)',
            },
          }}
        >
          {collapsed ? (
            <ChevronRight fontSize='small' />
          ) : (
            <ChevronLeft fontSize='small' />
          )}
        </IconButton>
      </Box>

      {/* Menu Items */}
      <Box
        sx={{
          flexGrow: 1,
          overflow: isEffectivelyCollapsed ? 'hidden' : 'auto', // Ẩn scroll khi collapsed
          // Custom scrollbar với auto-hide nhưng giữ nguyên không gian
          ...(!isEffectivelyCollapsed && {
            '&::-webkit-scrollbar': {
              width: 6, // Luôn giữ nguyên width để không gian không thay đổi
            },
            '&::-webkit-scrollbar-track': {
              background: 'transparent',
            },
            '&::-webkit-scrollbar-thumb': {
              background: showScrollbar
                ? alpha(theme.palette.text.secondary, 0.3)
                : 'transparent', // Chỉ thay đổi màu, không thay đổi kích thước
              borderRadius: 3,
              transition: 'background-color 0.3s ease-out',
            },
            '&:hover': {
              '&::-webkit-scrollbar-thumb': {
                background: alpha(theme.palette.text.secondary, 0.4),
                '&:hover': {
                  background: alpha(theme.palette.text.secondary, 0.6),
                },
              },
            },
            // Firefox scrollbar - luôn hiển thị nhưng trong suốt khi không hover
            scrollbarWidth: 'thin',
            scrollbarColor: showScrollbar
              ? `${alpha(theme.palette.text.secondary, 0.3)} transparent`
              : 'transparent transparent',
          }),
        }}
        onMouseEnter={handleScrollAreaMouseEnter}
        onMouseLeave={handleScrollAreaMouseLeave}
      >
        <List sx={{ py: 0.5 }}>
          {filteredMenuData.map(item => renderMenuItem(item))}
        </List>
      </Box>

      {/* Footer */}
      <Box
        sx={{
          p: isEffectivelyCollapsed ? 1 : 1.5, // Giảm padding
          borderTop: `1px solid ${theme.palette.divider}`,
          textAlign: 'center',
        }}
      >
        {!isEffectivelyCollapsed && (
          <Typography
            variant='caption'
            sx={{
              fontSize: '0.7rem',
              textAlign: 'center',
            }}
          >
            Version 1.0.0
          </Typography>
        )}
      </Box>
    </Box>
  )

  return (
    <Drawer
      variant={variant}
      open={open}
      onClose={onClose}
      sx={{
        width: drawerWidth,
        flexShrink: 0,
        '& .MuiDrawer-paper': {
          width: drawerWidth,
          boxSizing: 'border-box',
          transition: theme.transitions.create(['width'], {
            easing: theme.transitions.easing.easeInOut, // Mượt mà hơn
            duration: theme.transitions.duration.standard, // Chậm hơn một chút
          }),
          border: 'none',
          boxShadow: theme.shadows[3],
          bgcolor: theme.palette.background.paper,
        },
      }}
      ModalProps={{
        keepMounted: true, // Better open performance on mobile.
      }}
    >
      {drawerContent}
    </Drawer>
  )
}

export default Sidebar
