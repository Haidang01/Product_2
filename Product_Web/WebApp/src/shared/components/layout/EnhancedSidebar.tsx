import React, { useState, useCallback } from 'react'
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
  Tooltip,
  Chip,
  Avatar,
  Stack,
} from '@mui/material'
import {
  ExpandLess,
  ExpandMore,
  ChevronLeft,
  ChevronRight,
  FiberManualRecord,
} from '@mui/icons-material'
import { useMenuData } from './menuData'
import { MenuItem } from '@/shared/types'

interface EnhancedSidebarProps {
  open: boolean
  onClose: () => void
  variant?: 'permanent' | 'persistent' | 'temporary'
  width?: number
  showBadges?: boolean
  showDividers?: boolean
  colorScheme?: 'light' | 'dark' | 'custom'
}

const DRAWER_WIDTH = 280
const COLLAPSED_WIDTH = 72

const EnhancedSidebar: React.FC<EnhancedSidebarProps> = ({
  open,
  onClose,
  variant = 'permanent',
  width = DRAWER_WIDTH,
  showBadges = true,
  showDividers = true,
  colorScheme = 'light',
}) => {
  const theme = useTheme()
  const location = useLocation()
  const navigate = useNavigate()
  const menuData = useMenuData()
  const [collapsed, setCollapsed] = useState(false)
  const [expandedItems, setExpandedItems] = useState<string[]>([
    'master',
    'system',
  ])

  const drawerWidth = collapsed ? COLLAPSED_WIDTH : width

  const handleToggleExpand = useCallback((itemId: string) => {
    setExpandedItems(prev =>
      prev.includes(itemId)
        ? prev.filter(id => id !== itemId)
        : [...prev, itemId]
    )
  }, [])

  const handleNavigate = useCallback(
    (route: string) => {
      navigate(route)
      if (variant === 'temporary') {
        onClose()
      }
    },
    [navigate, variant, onClose]
  )

  const isActive = useCallback(
    (route: string) => {
      return (
        location.pathname === route ||
        (route !== '/' && location.pathname.startsWith(route))
      )
    },
    [location.pathname]
  )

  const isParentActive = useCallback(
    (children: MenuItem[]) => {
      return children.some(child => isActive(child.route))
    },
    [isActive]
  )

  const handleToggleCollapse = useCallback(() => {
    setCollapsed(!collapsed)
  }, [collapsed])

  // Custom theme colors based on scheme
  const getThemeColors = () => {
    switch (colorScheme) {
      case 'dark':
        return {
          background: theme.palette.grey[900],
          activeBackground: alpha(theme.palette.primary.main, 0.15),
          hoverBackground: alpha(theme.palette.primary.main, 0.08),
          textPrimary: theme.palette.common.white,
          textSecondary: theme.palette.grey[400],
          border: theme.palette.grey[800],
        }
      case 'custom':
        return {
          background: '#1e293b',
          activeBackground: alpha('#3b82f6', 0.15),
          hoverBackground: alpha('#3b82f6', 0.08),
          textPrimary: '#f8fafc',
          textSecondary: '#94a3b8',
          border: '#334155',
        }
      default:
        return {
          background: theme.palette.background.paper,
          activeBackground: alpha(theme.palette.primary.main, 0.12),
          hoverBackground: alpha(theme.palette.primary.main, 0.08),
          textPrimary: theme.palette.text.primary,
          textSecondary: theme.palette.text.secondary,
          border: theme.palette.divider,
        }
    }
  }

  const colors = getThemeColors()

  // Filter menu items based on permissions
  const filteredMenuData = menuData.filter(item => {
    if (item.hasPermission === false) return false
    if (item.children) {
      const filteredChildren = item.children.filter(
        child => child.hasPermission !== false
      )
      return filteredChildren.length > 0
    }
    return true
  })

  const renderMenuItem = (item: MenuItem, level = 0) => {
    const hasChildren = item.children && item.children.length > 0
    const isExpanded = expandedItems.includes(item.id)
    const itemIsActive = isActive(item.route)
    const parentIsActive = hasChildren
      ? isParentActive(item.children || [])
      : false

    // Filter children based on permissions
    const filteredChildren =
      item.children?.filter(child => child.hasPermission !== false) || []

    if (hasChildren && filteredChildren.length === 0) {
      return null
    }

    const handleClick = () => {
      if (hasChildren) {
        handleToggleExpand(item.id)
      } else {
        handleNavigate(item.route)
      }
    }

    const isGroupActive = itemIsActive || parentIsActive

    const listItemSx = {
      display: 'block',
      px: collapsed ? 1 : 2,
      py: 0.5,
      pl: level > 0 ? (collapsed ? 1 : 2 + level * 1.5) : collapsed ? 1 : 2,
    }

    const listItemButtonSx = {
      minHeight: 48,
      justifyContent: collapsed ? 'center' : 'initial',
      borderRadius: 2,
      mx: 0.5,
      mb: 0.5,
      bgcolor: isGroupActive ? colors.activeBackground : 'transparent',
      color: isGroupActive ? theme.palette.primary.main : colors.textPrimary,
      position: 'relative',
      overflow: 'hidden',
      '&:hover': {
        bgcolor: colors.hoverBackground,
        color: theme.palette.primary.main,
        transform: 'translateX(4px)',
        transition: theme.transitions.create(
          ['transform', 'background-color'],
          {
            duration: theme.transitions.duration.shorter,
          }
        ),
      },
      '&::before':
        isGroupActive && !collapsed
          ? {
              content: '""',
              position: 'absolute',
              left: 0,
              top: 0,
              bottom: 0,
              width: 3,
              bgcolor: theme.palette.primary.main,
              borderRadius: '0 2px 2px 0',
            }
          : {},
    }

    const listItemIconSx = {
      minWidth: 0,
      mr: collapsed ? 0 : 2.5,
      justifyContent: 'center',
      color: 'inherit',
      position: 'relative',
    }

    const listItemTextSx = {
      opacity: collapsed ? 0 : 1,
      '& .MuiListItemText-primary': {
        fontSize: level > 0 ? '0.8rem' : '0.875rem',
        fontWeight: isGroupActive ? 600 : 400,
        lineHeight: 1.4,
      },
    }

    return (
      <React.Fragment key={item.id}>
        <ListItem sx={listItemSx} disablePadding>
          <Tooltip
            title={collapsed ? item.label : ''}
            placement='right'
            disableHoverListener={!collapsed}
            arrow
          >
            <ListItemButton sx={listItemButtonSx} onClick={handleClick}>
              <ListItemIcon sx={listItemIconSx}>
                {level > 0 && !collapsed ? (
                  <FiberManualRecord sx={{ fontSize: 8, ml: 1 }} />
                ) : (
                  item.icon
                )}
                {isGroupActive && collapsed && (
                  <Box
                    sx={{
                      position: 'absolute',
                      right: -2,
                      top: '50%',
                      transform: 'translateY(-50%)',
                      width: 4,
                      height: 20,
                      bgcolor: theme.palette.primary.main,
                      borderRadius: '2px 0 0 2px',
                    }}
                  />
                )}
              </ListItemIcon>
              <ListItemText primary={item.label} sx={listItemTextSx} />
              {!collapsed && hasChildren && (
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.5 }}>
                  {showBadges && filteredChildren.length > 0 && (
                    <Chip
                      label={filteredChildren.length}
                      size='small'
                      sx={{
                        height: 18,
                        fontSize: '0.65rem',
                        bgcolor: alpha(theme.palette.primary.main, 0.1),
                        color: theme.palette.primary.main,
                      }}
                    />
                  )}
                  {isExpanded ? <ExpandLess /> : <ExpandMore />}
                </Box>
              )}
            </ListItemButton>
          </Tooltip>
        </ListItem>
        {hasChildren && !collapsed && (
          <Collapse in={isExpanded} timeout='auto' unmountOnExit>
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
    <Box
      sx={{
        display: 'flex',
        flexDirection: 'column',
        height: '100%',
        bgcolor: colors.background,
      }}
    >
      {/* Header */}
      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: collapsed ? 'center' : 'space-between',
          p: 2,
          minHeight: 64,
          borderBottom: showDividers ? `1px solid ${colors.border}` : 'none',
          position: 'relative',
        }}
      >
        {!collapsed ? (
          <Stack direction='row' alignItems='center' spacing={1.5}>
            <Avatar
              sx={{
                bgcolor: theme.palette.primary.main,
                width: 32,
                height: 32,
                fontSize: '0.875rem',
                fontWeight: 600,
              }}
            >
              HD
            </Avatar>
            <Box>
              <Typography
                variant='h6'
                sx={{
                  fontWeight: 700,
                  color: theme.palette.primary.main,
                  fontSize: '1rem',
                  lineHeight: 1.2,
                }}
              >
                HD Product
              </Typography>
              <Typography
                variant='caption'
                sx={{
                  color: colors.textSecondary,
                  fontSize: '0.7rem',
                  lineHeight: 1,
                }}
              >
                Management System
              </Typography>
            </Box>
          </Stack>
        ) : (
          <Avatar
            sx={{
              bgcolor: theme.palette.primary.main,
              width: 32,
              height: 32,
              fontSize: '0.875rem',
              fontWeight: 600,
            }}
          >
            HD
          </Avatar>
        )}

        <IconButton
          onClick={handleToggleCollapse}
          size='small'
          sx={{
            color: colors.textSecondary,
            bgcolor: alpha(theme.palette.primary.main, 0.08),
            width: 28,
            height: 28,
            '&:hover': {
              bgcolor: alpha(theme.palette.primary.main, 0.15),
              color: theme.palette.primary.main,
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
      <Box sx={{ flexGrow: 1, overflow: 'auto', py: 1 }}>
        <List sx={{ px: 0.5 }}>
          {filteredMenuData.map((item, index) => (
            <React.Fragment key={item.id}>
              {showDividers && index > 0 && index % 3 === 0 && !collapsed && (
                <Box
                  sx={{
                    mx: 2,
                    my: 1,
                    borderBottom: `1px solid ${colors.border}`,
                  }}
                />
              )}
              {renderMenuItem(item)}
            </React.Fragment>
          ))}
        </List>
      </Box>

      {/* Footer */}
      <Box
        sx={{
          p: 2,
          borderTop: showDividers ? `1px solid ${colors.border}` : 'none',
          textAlign: 'center',
        }}
      >
        {!collapsed ? (
          <Stack spacing={0.5}>
            <Typography
              variant='caption'
              sx={{
                color: colors.textSecondary,
                fontSize: '0.7rem',
                fontWeight: 500,
              }}
            >
              Version 1.0.0
            </Typography>
            <Typography
              variant='caption'
              sx={{
                color: alpha(colors.textSecondary, 0.7),
                fontSize: '0.65rem',
              }}
            >
              © 2024 HD Product
            </Typography>
          </Stack>
        ) : (
          <Box
            sx={{
              width: 8,
              height: 8,
              borderRadius: '50%',
              bgcolor: theme.palette.success.main,
              mx: 'auto',
            }}
          />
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
            easing: theme.transitions.easing.sharp,
            duration: theme.transitions.duration.enteringScreen,
          }),
          border: 'none',
          boxShadow:
            colorScheme === 'light' ? theme.shadows[3] : theme.shadows[8],
          overflow: 'hidden',
        },
      }}
      ModalProps={{
        keepMounted: true,
      }}
    >
      {drawerContent}
    </Drawer>
  )
}

export default EnhancedSidebar
