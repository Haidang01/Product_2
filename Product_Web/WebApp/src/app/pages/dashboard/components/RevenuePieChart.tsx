import React, { useState } from 'react';
import { PieChart, Pie, Cell, Tooltip, Legend, ResponsiveContainer } from 'recharts';
import { Box, Card, Divider, IconButton, Modal, Typography } from '@mui/material';
import ZoomInIcon from '@mui/icons-material/ZoomIn';
import { useTranslation } from 'react-i18next';
import { BootstrapTooltip } from '@/shared/components';
import { PieCharResult } from '../DashboardPage';

const COLORS = ['#0088FE', '#00C49F', '#FFBB28', '#FF8042', '#FF8C00', '#BEBEBE'];

interface RevenuePieChartProps {
  pieChartData: PieCharResult[];
}

const RevenuePieChart: React.FC<RevenuePieChartProps> = ({ pieChartData }) => {
  const { t } = useTranslation();
  const [openModal, setOpenModal] = useState(false);
  const handleOpen = () => setOpenModal(true);
  const handleClose = () => setOpenModal(false);

  return (
    <>
      <Card variant="outlined" style={{ padding: '10px 20px 20px 20px', marginTop: '20px' }}>
        <Box display="flex" justifyContent="space-between" alignItems="center">
          <Typography variant="h5" gutterBottom>
            {t("dashBoard.revenue_by_customer")}
          </Typography>
          <BootstrapTooltip title={t("dashBoard.zoom")} placement="top">
            <IconButton onClick={handleOpen}>
              <ZoomInIcon />
            </IconButton>
          </BootstrapTooltip>
        </Box>
        <Divider sx={{ mb: 2 }} />
        <ResponsiveContainer width="100%" height={220}>
          <PieChart>
            <Pie
              data={pieChartData}
              dataKey="revenue"
              nameKey="customerName"
              cx="50%"
              cy="50%"
              outerRadius={80}
              label
            >
              {pieChartData.map((_, index) => (
                <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
              ))}
            </Pie>
            <Tooltip />
            <Legend layout="vertical" align="right" verticalAlign="top" />
          </PieChart>
        </ResponsiveContainer>
      </Card>

      {/* Modal */}
      <Modal open={openModal} onClose={handleClose}>
        <Box
          sx={{
            position: 'absolute',
            top: '50%',
            left: '50%',
            transform: 'translate(-50%, -50%)',
            width: '80%',
            height: '80%',
            bgcolor: 'background.paper',
            boxShadow: 24,
            p: 4,
            borderRadius: 2,
          }}
        >
          <Typography variant="h5" gutterBottom>
            {t("dashBoard.revenue_by_customer")}
          </Typography>
          <ResponsiveContainer width="100%" height="90%">
            <PieChart>
              <Pie
                data={pieChartData}
                dataKey="revenue"
                nameKey="customerName"
                cx="50%"
                cy="50%"
                outerRadius={270}
                label
              >
                {pieChartData.map((_, index) => (
                  <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                ))}
              </Pie>
              <Tooltip />
              <Legend layout="vertical" align="right" verticalAlign="top" />
            </PieChart>
          </ResponsiveContainer>
        </Box>
      </Modal>
    </>
  );
};


export default RevenuePieChart;

