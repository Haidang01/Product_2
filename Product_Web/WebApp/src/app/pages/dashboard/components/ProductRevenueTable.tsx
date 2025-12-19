import React, { useState } from 'react';
import { Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Divider, Card, Box, IconButton, Modal, Typography } from '@mui/material';
import { ResponsiveContainer } from 'recharts';
import ZoomInIcon from '@mui/icons-material/ZoomIn';
import { useTranslation } from 'react-i18next';
import { BootstrapTooltip } from '@/shared/components';
import { TableChartResult } from '../DashboardPage';

interface ProductRevenueTableProps {
  tableChart: TableChartResult[];
}

const ProductRevenueTable: React.FC<ProductRevenueTableProps> = ({ tableChart }) => {
  const { t } = useTranslation();
  const [openModal, setOpenModal] = useState(false);
  const handleOpen = () => setOpenModal(true);
  const handleClose = () => setOpenModal(false);
  return (
    <Card variant='outlined' style={{ padding: '10px 20px 20px 20px', marginTop: '20px' }}>
      <Box display="flex" justifyContent="space-between" alignItems="center">
        <Typography variant="h5" gutterBottom>
          {t("dashBoard.top5_revenue_products")}
        </Typography>
        <BootstrapTooltip title={t("dashBoard.zoom")} placement="top">
          <IconButton onClick={handleOpen}>
            <ZoomInIcon />
          </IconButton>
        </BootstrapTooltip>
      </Box>
      <Divider sx={{ mb: 1 }} />
      <TableContainer style={{ height: 180, overflowY: 'scroll' }} >
        <Table stickyHeader>
          <TableHead>
            <TableRow sx={{ height: '36px' }}>
              <TableCell align="left" sx={{ py: 0.5 }}>#</TableCell>
              <TableCell align="left" sx={{ py: 0.5 }}>{t("dashBoard.product")}</TableCell>
              <TableCell align="right" sx={{ py: 0.5 }}>{t("dashBoard.revenue")}</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {tableChart.length === 0 && (
              <TableRow>
                <TableCell colSpan={3} align="center" sx={{ py: 7, border: "none", fontSize: 12 }}>
                  {t("table.noRecordsToDisplay")}
                </TableCell>
              </TableRow>
            )}
            {tableChart.map((product, index) => (
              <TableRow key={index} sx={{ height: '36px' }}>
                <TableCell align="left" sx={{ py: 0.5 }}>{index + 1}</TableCell>
                <TableCell align="left" sx={{ py: 0.5 }}>{product.productCode + ` (${product.productName})`}</TableCell>
                <TableCell align="right" sx={{ py: 0.5 }}>{product.totalRevenue}</TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
      <Modal open={openModal} onClose={handleClose}>
        <Box
          sx={{
            position: 'absolute',
            top: '50%',
            left: '50%',
            transform: 'translate(-50%, -50%)',
            width: '50%',
            height: '60%',
            bgcolor: 'background.paper',
            boxShadow: 24,
            borderRadius: 2,
            p: 4,
          }}
        >
          <Typography variant="h4" gutterBottom >
            {t("dashBoard.top5_revenue_products")}
          </Typography>
          <ResponsiveContainer width="100%" height="90%">
            <TableContainer >
              <Table stickyHeader>
                <TableHead>
                  <TableRow sx={{ fontWeight: 500 }}>
                    <TableCell align="left" sx={{ fontWeight: 500, fontSize: 15 }}>#</TableCell>
                    <TableCell align="left" sx={{ fontWeight: 500, fontSize: 15 }}>{t("dashBoard.product")}</TableCell>
                    <TableCell align="right" sx={{ fontWeight: 500, fontSize: 15 }}>{t("dashBoard.revenue")}</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {tableChart.map((product, index) => (
                    <TableRow key={index} sx={{ height: '36px' }}>
                      <TableCell align="left" sx={{ fontWeight: 500, fontSize: 13 }}>{index + 1}</TableCell>
                      <TableCell align="left" sx={{ fontWeight: 500, fontSize: 13 }}>{product.productCode + ` (${product.productName})`}</TableCell>
                      <TableCell align="right" sx={{ fontWeight: 500, fontSize: 13 }}>{product.totalRevenue}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </TableContainer>
          </ResponsiveContainer>
        </Box>
      </Modal>
    </Card>
  );
};

export default ProductRevenueTable;
