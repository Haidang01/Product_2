import React, { useEffect, useState } from 'react';
import {
  Box,
  Card,
  Divider,
  IconButton,
  Modal,
  Typography,
  useTheme,
} from '@mui/material';
import {
  ComposedChart,
  Bar,
  Line,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from 'recharts';
import ZoomInIcon from '@mui/icons-material/ZoomIn';
import { useTranslation } from 'react-i18next';
import { BootstrapTooltip } from '@/shared/components';
import { BarChartResult } from '../DashboardPage';

interface RevenueBarLineChartProps {
  barChartData: BarChartResult[];
  period?: string;
}

const RevenueBarLineChart: React.FC<RevenueBarLineChartProps> = ({ barChartData }) => {
  const { t } = useTranslation();
  const [dataSource, setDataSource] = React.useState<BarChartResult[]>([]);
  const theme = useTheme();
  const [openModal, setOpenModal] = useState(false);

  const handleOpen = () => setOpenModal(true);
  const handleClose = () => setOpenModal(false);
  useEffect(() => {
    const updatedDataSource = barChartData.map(data => ({
      ...data,
      timePeriod: data.timePeriod.toString(),
    }));
    setDataSource(updatedDataSource);
  }, [barChartData]);
  return (
    <Card variant='outlined' style={{ padding: '10px 20px 20px 20px', marginTop: '20px' }}>
      <Box display="flex" justifyContent="space-between" alignItems="center">
        <Typography variant="h5" gutterBottom>
          {t("dashBoard.revenue_over_time")}
        </Typography>
        <BootstrapTooltip title={t("dashBoard.zoom")} placement="top">
          <IconButton onClick={handleOpen}>
            <ZoomInIcon />
          </IconButton>
        </BootstrapTooltip>
      </Box>
      <Divider sx={{ mb: 2 }} />
      <ResponsiveContainer width="100%" minHeight={500}>
        <ComposedChart data={dataSource}>
          <CartesianGrid strokeDasharray="3 3" />
          <XAxis
            tick={{ fill: theme.palette.text.primary, fontSize: 12 }}
            dataKey={"timePeriod"}
            label={{
              value: t("dashBoard.time"),
              position: 'insideBottom',
              offset: -2,
              fill: theme.palette.text.primary,
              fontSize: 14,
              fontWeight: 500
            }}
          />
          <YAxis
            tick={{ fill: theme.palette.text.primary, fontSize: 12 }}
            tickSize={10}
            tickFormatter={(value) => new Intl.NumberFormat('en-US').format(value)}
            label={{
              value: t("dashBoard.revenue"),
              angle: -90,
              position: 'insideLeft',
              offset: 1,
              fill: theme.palette.text.primary,
              fontSize: 14,
              fontWeight: 500
            }}
          />
          <Tooltip />
          <Legend
            align="center"
            verticalAlign="top"
          />

          <Bar
            dataKey="revenue"
            fill="#5470c6"
            name={`${t("dashBoard.revenue")} (${t("dashBoard.column_chart")})`}
          />
          <Line
            type="monotone"
            dataKey="revenue"
            stroke="#91cc75"
            strokeWidth={2}
            dot={{ r: 5 }}
            activeDot={{ r: 8 }}
            name={`${t("dashBoard.revenue")} (${t("dashBoard.line_chart")})`}
          />
        </ComposedChart>
      </ResponsiveContainer>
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
            borderRadius: 2,
            p: 4,
          }}
        >
          <Typography variant="h5" gutterBottom>
            {t("dashBoard.revenue_over_time")}
          </Typography>
          <ResponsiveContainer width="100%" height="90%">
            <ComposedChart data={dataSource}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis
                tick={{ fill: theme.palette.text.primary, fontSize: 12 }}
                dataKey={"timePeriod"}
                label={{
                  value: t("dashBoard.time"),
                  position: 'insideBottom',
                  offset: -2,
                  fill: theme.palette.text.primary,
                  fontSize: 14,
                  fontWeight: 500
                }}
              />
              <YAxis
                tick={{ fill: theme.palette.text.primary, fontSize: 12 }}
                tickSize={10}
                tickFormatter={(value) => new Intl.NumberFormat('en-US').format(value)}
                label={{
                  value: t("dashBoard.revenue"),
                  angle: -90,
                  position: 'insideLeft',
                  offset: 1,
                  fill: theme.palette.text.primary,
                  fontSize: 14,
                  fontWeight: 500
                }}
              />
              <Tooltip />
              <Legend align='center' verticalAlign='top' />
              <Bar dataKey="revenue" fill={"#5470c6"} name={`${t("dashBoard.revenue")} (${t("dashBoard.column_chart")})`} />
              <Line
                type="monotone"
                dataKey="revenue"
                stroke="#91cc75"
                strokeWidth={2}
                dot={{ r: 5 }}
                activeDot={{ r: 8 }}
                name={`${t("dashBoard.revenue")} (${t("dashBoard.line_chart")})`}
              />
            </ComposedChart>
          </ResponsiveContainer>
        </Box>
      </Modal>
    </Card>
  );
};

export default RevenueBarLineChart;


