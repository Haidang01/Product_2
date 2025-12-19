import stockInService from '@/shared/api/services/StockInServices';
import { SCREEN_CODES } from '@/shared/constants';
import {
  useListQuery,
  useDetailQuery,
  useUpdateMutation,
} from '../useBaseQueries';
import { useQuery } from '@tanstack/react-query';

interface SearchCriteria {
  [key: string]: any
}

export const STOCKIN_QUERY_KEYS = {
  all: [SCREEN_CODES.STOCK.STOCK_IN],
  lists: () => [...STOCKIN_QUERY_KEYS.all, 'list'],
  details: () => [...STOCKIN_QUERY_KEYS.all, 'detail'],
  control: () => [...STOCKIN_QUERY_KEYS.all, 'control'],
  initControl: () => [...STOCKIN_QUERY_KEYS.all, 'init-control'],
  detail: (id: string) => [...STOCKIN_QUERY_KEYS.details(), id],
};

export const useStockInSearch = (searchCriteria: SearchCriteria, page: number, pageSize: number, enabled = true) =>
  useListQuery(
    STOCKIN_QUERY_KEYS.lists(),
    stockInService.search.bind(stockInService),
    searchCriteria,
    page,
    pageSize,
    { enabled }
  );

export const useStockInDetail = (id: string, enabled = true) =>
  useDetailQuery(
    STOCKIN_QUERY_KEYS.detail(id),
    stockInService.getDetail.bind(stockInService),
    id,
    { enabled: !!id && enabled }
  );

export const useStockInUpsert = () =>
  useUpdateMutation(
    (data: any) => stockInService.upsert(data),
    [STOCKIN_QUERY_KEYS.lists()]
  );

export const useStockInInitControl = () => {
  return useQuery({
    queryKey: STOCKIN_QUERY_KEYS.initControl(),
    queryFn: () => stockInService.initControl(),
    staleTime: 5 * 60 * 1000, // Cache 5 minutes
    gcTime: 10 * 60 * 1000, // Keep in cache for 10 minutes
  });
};
