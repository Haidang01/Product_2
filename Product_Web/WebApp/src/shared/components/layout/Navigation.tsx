import React, { useState } from 'react'
import {
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Collapse,
  Box,
  Typography,
} from '@mui/material'
import { ExpandMore } from '@mui/icons-material'
import { useNavigate, useLocation } from 'react-router-dom'
import { BootstrapTooltip } from '../ui'
import { MenuCategory, MenuItem, useMenuData } from './menuData'


interface NavigationProps {
  drawerOpen?: boolean
}



const Navigation: React.FC<NavigationProps> = ({ drawerOpen }) => {
  const [expandedCategories, setExpandedCategories] = useState<
    Record<string, boolean>
  >({
    [MenuCategory.DASHBOARD]: true,
  })
  const menuItems = useMenuData()
  const location = useLocation()
  const navigate = useNavigate()
  const activeRoute = location.pathname
  // Tái cấu trúc menu để tổ chức thành các nhóm

  // Kiểm tra xem menu hiện tại có phải là menu hoạt động không
  const isMenuActive = (route: string, currentPath: string): boolean => {
    if (route === '#') return false
    return currentPath === route || currentPath.startsWith(`${route}/`)
  }

  // Kiểm tra xem có menu con nào đang hoạt động không
  const hasActiveChild = (
    children: MenuItem[] | undefined,
    currentPath: string
  ): boolean => {
    if (!children) return false
    return children.some(child => {
      const childRoute = child.route === '#' ? '' : child.route
      return (
        isMenuActive(childRoute, currentPath) ||
        hasActiveChild(child.children, currentPath)
      )
    })
  }

  // Xử lý khi click vào menu
  const handleMenuClick = (item: MenuItem, isCategory: boolean = false) => {
    // Nếu là menu category, chỉ toggle trạng thái mở/đóng
    if (isCategory || item.children?.length) {
      setExpandedCategories(prev => ({
        ...prev,
        [item.id]: !prev[item.id],
      }))
      return
    }
    // Nếu là menu thường và không phải URL đặc biệt, điều hướng đến route tương ứng
    if (item.route && item.route !== '#') {
      navigate(item.route)
    }
  }

  // Tự động mở các category chứa menu đang active
  React.useEffect(() => {
    const updates: Record<string, boolean> = {}

    menuItems.forEach(item => {
      if (hasActiveChild(item.children, activeRoute)) {
        updates[item.id] = true
      }
    })

    if (Object.keys(updates).length > 0) {
      setExpandedCategories(prev => ({
        ...prev,
        ...updates,
      }))
    }
  }, [activeRoute, menuItems])  // Render menu category (các nhóm menu chính)
  const renderMenuCategory = (item: MenuItem) => {
    if (!item.hasPermission) return null

    const isActive = item.route !== '#' && isMenuActive(item.route, activeRoute)
    const hasActive = hasActiveChild(item.children, activeRoute)
    const isExpanded = expandedCategories[item.id]

    return (
      <React.Fragment key={item.id}>
        {/* Category Header */}
        <Box
          sx={{
            mt: 1,
            mb: 0.5,
            mx: 1,
            borderRadius: 1,
            overflow: 'hidden',
            backgroundColor:
              hasActive || isActive ? 'primary.light' : 'transparent',
            transition: 'background-color 0.2s ease',
          }}
        >
          <ListItemButton
            onClick={() => handleMenuClick(item, hasActive)}
            sx={{
              borderRadius: 1,
              py: 1.5,
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'space-between',
              pl: 2,
              pr: 1,
              '&:hover': {
                backgroundColor: 'action.hover',
              },
            }}
          >
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
              <ListItemIcon
                sx={{
                  minWidth: 'auto',
                  color:
                    hasActive || isActive ? 'primary.main' : 'text.secondary',
                }}
              >
                {item.icon}
              </ListItemIcon>
              {drawerOpen && (
                <Typography
                  variant='subtitle1'
                  sx={{
                    fontWeight: hasActive || isActive ? 600 : 500,
                    color:
                      hasActive || isActive ? 'primary.main' : 'text.primary',
                    fontSize: '0.875rem',
                  }}
                >
                  {item.label}
                </Typography>
              )}
            </Box>

            {drawerOpen && item.children && (
              <ExpandMore
                fontSize='small'
                sx={{
                  transform: isExpanded ? 'rotate(0deg)' : 'rotate(-90deg)',
                  transition: 'transform 0.3s ease',
                  color:
                    hasActive || isActive ? 'primary.main' : 'text.secondary',
                }}
              />
            )}
          </ListItemButton>
        </Box>

        {/* Category Children */}
        {item.children && (
          <Collapse in={drawerOpen && isExpanded} timeout='auto' unmountOnExit>
            <List component='div' disablePadding>
              {item.children.map(child => renderMenuItem(child))}
            </List>
          </Collapse>
        )}
      </React.Fragment>
    )
  }

  // Render menu item (các mục menu con)
  // eslint-disable-next-line @typescript-eslint/no-unused-vars
  const renderMenuItem = (item: MenuItem) => {
    if (!item.hasPermission) return null

    const isActive = item.route !== '#' && isMenuActive(item.route, activeRoute)
    const hasActive = hasActiveChild(item.children, activeRoute)

    const menuItem = (
      <ListItemButton
        sx={{
          pl: 4,
          py: 1,
          '&.Mui-selected': {
            color: isActive ? 'primary.main' : 'text.disabled',
          },
          '&.Mui-disabled': { opacity: 0.6 },
          backgroundColor: isActive ? 'primary.lighter' : 'transparent',
          '&::before': {
            content: '""',
            display: 'block',
            position: 'absolute',
            top: 0,
            left: 0,
            width: '3px',
            height: '100%',
            backgroundColor: isActive ? 'primary.main' : 'primary.light',
          },
          transition: 'background-color 0.3s ease, transform 0.3s ease',
          '&:hover': {
            backgroundColor: 'action.hover',
            transform: 'scale(1.01)',
          },
        }}
        disabled={item.isDisabled}
        onClick={() => handleMenuClick(item)}
      >
        <ListItemIcon
          sx={{
            minWidth: '30px',
            color: isActive ? 'primary.main' : 'text.secondary',
          }}
        >
          {item.icon}
        </ListItemIcon>

        {drawerOpen && (
          <ListItemText
            primary={item.label}
            primaryTypographyProps={{
              noWrap: true,
              sx: {
                fontSize: '0.85rem',
                fontWeight: isActive ? 500 : 400,
                color: isActive ? 'primary.main' : 'text.primary',
              },
            }}
          />
        )}
      </ListItemButton>
    )

    // Sử dụng tooltip khi sidebar đóng
    return (
      <React.Fragment key={item.id}>
        {!drawerOpen ? (
          <BootstrapTooltip title={item.label} placement='right' arrow>
            {menuItem}
          </BootstrapTooltip>
        ) : (
          menuItem
        )}

        {/* Render children nếu có */}
        {item.children && drawerOpen && (
          <Collapse in={hasActive} timeout='auto' unmountOnExit>
            <List component='div' disablePadding sx={{ pl: 2 }}>
              {item.children.map(child => renderMenuItem(child))}
            </List>
          </Collapse>
        )}
      </React.Fragment>
    )
  }

  // Thêm style cho container menu
  const StyledList = React.useMemo(() => {
    return {
      width: '100%',
      pt: 1,
      pb: 2,
      px: drawerOpen ? 1 : 0.5,
      transition: 'padding 0.3s ease',
      overflowX: 'hidden',
      overflowY: 'auto',
    }
  }, [drawerOpen])

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', height: '100%' }}>
      {/* Danh sách menu */}
      <List component='nav' sx={StyledList}>
        {menuItems
          .filter(item => item.hasPermission)
          .map(item => renderMenuCategory(item))}
      </List>
    </Box>
  )
}

export default React.memo(Navigation)
