import { useEffect, useState } from 'react'
import {
  Stack,
  Box,
  Typography,
  Paper,
  Grid,
  Divider,
  Select,
  MenuItem,
  FormControl,
  InputLabel,
  SelectChangeEvent,
} from '@mui/material'
import { PageHelmet } from '@/shared/components/ui'
import DetailModal from '@app/pages/stock/warehouse-diagram/components/DetailModal.tsx'
import warehouseDiagramService from '@shared/api/services/warehouseDiagramService.ts'
// ==== Types ====
enum SlotStatus {
  EMPTY = 'EMPTY', // Chưa có hàng
  ONE = 'ONE', // Đang có hàng (1 pallet)
  FULL = 'FULL', // Đã đầy (2 pallet)
  SELECTED = 'SELECTED', // Vị trí đang chọn
}

interface WarehouseSlot {
  id: string
  warehouse: string
  warehouseName: string
  status: SlotStatus
}

interface WarehouseOption {
  value: string
  label: string
}

interface StatusColor {
  bg: string
  color: string
  label: string
}

// ==== Màu trạng thái ====
const statusColors: Record<SlotStatus, StatusColor> = {
  [SlotStatus.EMPTY]: {
    bg: '#f5f5f5',
    color: '#757575',
    label: 'Chưa có hàng',
  },
  [SlotStatus.ONE]: {
    bg: '#64b5f6',
    color: '#fff',
    label: 'Đang có hàng (1 pallet)',
  },
  [SlotStatus.FULL]: {
    bg: '#ef5350',
    color: '#fff',
    label: 'Đã đầy (2 pallet)',
  },
  [SlotStatus.SELECTED]: {
    bg: '#43a047',
    color: '#fff',
    label: 'Vị trí đang chọn',
  },
}

const WarehouseDiagram = () => {
  const [slots, setSlots] = useState<WarehouseSlot[]>([])
  const [warehouses, setWarehouses] = useState<WarehouseOption[]>([])
  const [selectedSlot, setSelectedSlot] = useState<string | null>(null)
  const [selectedWarehouse, setSelectedWarehouse] = useState<string>('all')
  const [slotDetails, setSlotDetails] = useState<any[]>([])
  // Lọc kho
  const filteredSlots =
    selectedWarehouse === 'all'
      ? slots
      : slots.filter(s => s.warehouse === selectedWarehouse)

  const handleWarehouseChange = (event: SelectChangeEvent<string>) => {
    setSelectedWarehouse(event.target.value)
  }

  const handleSlotClick = async (slotId: string, warehouse: string) => {
    setSelectedSlot(slotId)
    const slotDetails: any = await warehouseDiagramService.getSlotDetails(
      slotId,
      warehouse
    )
    setSlotDetails(slotDetails || [])
  }

  const getDiagram = async (warehouseCode: string = '') => {
    try {
      const response = await warehouseDiagramService.getDiagram(warehouseCode)
      console.log('Response from API:', response) // Debug
      // Nếu dùng axios trực tiếp, dữ liệu thật sự nằm trong response.data
      const data = response.data || {}
      setSlots(data.diagrams || [])
      setWarehouses(data.warehouses || [])
    } catch (error) {
      console.error('Failed to get diagram:', error)
    }
  }

  useEffect(() => {
    getDiagram('')
  }, [])

  return (
    <>
      <PageHelmet title='WarehouseDiagram' />
      <Stack spacing={3} sx={{ p: 2 }}>
        {/* Bộ lọc kho */}
        <Stack direction='row' spacing={3} alignItems='center'>
          <FormControl size='small' sx={{ minWidth: 200 }}>
            <InputLabel>Kho</InputLabel>
            <Select
              value={selectedWarehouse}
              label='Kho'
              onChange={handleWarehouseChange}
            >
              <MenuItem value='all'>Tất cả</MenuItem>
              {warehouses
                .filter(wh => wh.value)
                .map(wh => (
                  <MenuItem key={wh.value} value={wh.value}>
                    {wh.label}
                  </MenuItem>
                ))}
            </Select>
          </FormControl>
        </Stack>

        {/* Legend */}
        <Stack
          direction='row'
          spacing={3}
          justifyContent='center'
          flexWrap='wrap'
        >
          {Object.entries(statusColors).map(([key, { bg, label }]) => (
            <Stack key={key} direction='row' alignItems='center' spacing={1}>
              <Box
                sx={{
                  width: 24,
                  height: 24,
                  borderRadius: 1,
                  border: '1px solid #e0e0e0',
                  backgroundColor: bg,
                }}
              />
              <Typography variant='body2'>{label}</Typography>
            </Stack>
          ))}
        </Stack>
        <Paper elevation={2}>
          {/* Danh sách vị trí theo kho */}
          {filteredSlots.length > 0 ? (
            warehouses
              .filter(
                wh =>
                  selectedWarehouse === 'all' || wh.value === selectedWarehouse
              )
              .map(warehouse => {
                const warehouseSlots = filteredSlots.filter(
                  s => s.warehouse === warehouse.value
                )

                if (warehouseSlots.length === 0) return null

                return (
                  <Box key={warehouse.value} sx={{ p: 1 }}>
                    <Typography variant='h6' sx={{ fontWeight: 'bold' }}>
                      {warehouse.label}
                    </Typography>
                    <Divider sx={{ mb: 1 }} />

                    <Grid container spacing={2}>
                      {warehouseSlots.map(slot => {
                        const isSelected = selectedSlot === slot.id
                        const currentStatus = isSelected
                          ? SlotStatus.SELECTED
                          : slot.status
                        const { bg, color } = statusColors[currentStatus]

                        return (
                          <Grid item key={slot.id}>
                            <Box
                              onClick={() =>
                                handleSlotClick(slot.id, slot.warehouse)
                              }
                              sx={{
                                width: 50,
                                height: 50,
                                bgcolor: bg,
                                color,
                                display: 'flex',
                                justifyContent: 'center',
                                alignItems: 'center',
                                border: '1px solid #e0e0e0',
                                borderRadius: 1,
                                cursor: 'pointer',
                                fontSize: '0.9rem',
                                fontWeight: 'bold',
                                transition: '0.2s',
                                '&:hover': { transform: 'scale(1.05)' },
                              }}
                            >
                              {slot.id}
                            </Box>
                          </Grid>
                        )
                      })}
                    </Grid>
                  </Box>
                )
              })
          ) : (
            <Typography
              variant='body2'
              color='text.secondary'
              sx={{ textAlign: 'center', padding: 5 }}
            >
              Không có dữ liệu vị trí kho
            </Typography>
          )}
        </Paper>
      </Stack>
      <DetailModal
        open={!!selectedSlot}
        dataSource={slotDetails || []}
        title={`Chi tiết vị trí kho`}
        onClose={() => setSelectedSlot(null)}
      />
    </>
  )
}

export default WarehouseDiagram
