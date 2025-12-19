import { Box, Grid2 as Grid, Stack } from '@mui/material';
import { FilterDashboard, ProductionSummary } from './components';
import ProductRevenueTable from './components/ProductRevenueTable';
import RevenueBarChart from './components/RevenueBarChart';
import RevenuePieChart from './components/RevenuePieChart';
import dashboardService from '@/shared/api/services/dashboardService';

export interface BarChartResult {
  timePeriod: string;
  revenue?: number;
}
export interface ProductionSummaryResult {
  totalQuantity: number;
  completionRate: number;
  errorRate: number;
}
export interface PieCharResult {
  customerCode: string;
  customerName: string;
  revenue?: number;
}
export interface TableChartResult {
  productCode: string;
  productName: string;
  totalRevenue: number;
}
export interface DashboardResult {
  barChart: BarChartResult[];
  tableChart: TableChartResult[];
  pieChart: PieCharResult[];
  productionSummary: ProductionSummaryResult;
}

const DashboardPage = () => {
  const defaultSearchDto = {
    "type": "year",
    // "year": 2025,
    // "month": 2,
    // 'week': 2,
  }
  const [dashboardData, setDashboardData] = useState<DashboardResult | null>(null);
  const handleSearch = async (searchDto: Record<string, unknown> = defaultSearchDto) => {
    const response = await dashboardService.getDashboardData(searchDto);
    setDashboardData(response);
  }

  useEffect(() => {
    handleSearch();
  }, []);


  return (
    <Box>
      <FilterDashboard handleSearch={handleSearch} />
      <ProductionSummary data={{
        productionOutput: dashboardData?.productionSummary?.totalQuantity || 0,
        planCompletionRate: dashboardData?.productionSummary?.completionRate || 0,
        defectRate: dashboardData?.productionSummary?.errorRate || 0,
        machineDowntime: '2h',
      }} />
      <Grid container spacing={3}>
        <Grid size={7} >
          <RevenueBarChart barChartData={dashboardData?.barChart || []} />
        </Grid>
        <Grid size={5} gap={4}>
          <Stack>
            <RevenuePieChart pieChartData={dashboardData?.pieChart || []} />
            <ProductRevenueTable tableChart={dashboardData?.tableChart || []} />
          </Stack>
        </Grid>
      </Grid>
    </Box>
  );
};

export default DashboardPage;
