import Box from '@mui/material/Box'
import Toolbar from '@mui/material/Toolbar'
import Divider from '@mui/material/Divider'
import { Drawer, List } from '@mui/material'
import Navigation from './Navigation'
import { SimpleBarScroll } from '../ui'
interface DrawerProps {
  drawerOpen: boolean
  toggleDrawer: () => void
  drawerWidth: number
  transitionDuration?: string
}

const DrawerComponent = ({
  drawerOpen,
  drawerWidth,
  transitionDuration,
}: DrawerProps): JSX.Element => {
  return (
    <Drawer
      variant='permanent'
      anchor='left'
      open={drawerOpen}
      sx={{
        width: drawerWidth,
        flexShrink: 0,
        '& .MuiDrawer-paper': {
          width: drawerWidth,
          transition: `width ${transitionDuration} ease`,
          overflowX: 'hidden',
        },
      }}
    >
      <Box>
        <Link to={'/dashboard'}>
          <Toolbar
            sx={{
              display: 'flex',
              justifyContent: 'center',
              alignItems: 'center',
              transition: `width ${transitionDuration} ease`,
              width: '100%',
            }}
          >
            <img
              src='/icon_Product.png'
              alt='logo'
              style={{
                height: 35,
                width: 35,
                objectFit: 'contain',
              }}
            />
            <img
              src='/title_Product.png'
              alt='icon'
              style={{
                height: 35,
                objectFit: 'contain',
                opacity: drawerOpen ? 1 : 0,
                visibility: drawerOpen ? 'visible' : 'hidden',
                display: drawerOpen ? 'block' : 'none',
                transition: `opacity ${transitionDuration} ease, visibility 0s ${drawerOpen ? '0s' : transitionDuration}`,
              }}
            />
          </Toolbar>
        </Link>
        <Divider />
        <List
          sx={{
            padding: '0 !important',
            transition: `width ${transitionDuration} ease`,
            height: 'calc(100vh - 64px)',
            overflowY: 'auto',
          }}
        >
          <SimpleBarScroll
            sx={{
              '& .simplebar-content': {
                display: 'flex',
                flexDirection: 'column',
              },
            }}
          >
            <Navigation drawerOpen={drawerOpen} />
          </SimpleBarScroll>
        </List>
      </Box>
    </Drawer>
  )
}

export default DrawerComponent
