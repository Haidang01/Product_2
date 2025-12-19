import stockOutService from '@/shared/api/services/StockOutServices';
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

export const STOCKOUT_QUERY_KEYS = {
    all: [SCREEN_CODES.STOCK.STOCK_OUT],
    lists: () => [...STOCKOUT_QUERY_KEYS.all, 'list'],
    details: () => [...STOCKOUT_QUERY_KEYS.all, 'detail'],
    control: () => [...STOCKOUT_QUERY_KEYS.all, 'control'],
    initControl: () => [...STOCKOUT_QUERY_KEYS.all, 'init-control'],
    detail: (id: string) => [...STOCKOUT_QUERY_KEYS.details(), id],
};

export const useStockOutSearch = (searchCriteria: SearchCriteria, page: number, pageSize: number, enabled = true) =>
    useListQuery(
        STOCKOUT_QUERY_KEYS.lists(),
        stockOutService.search.bind(stockOutService),
        searchCriteria,
        page,
        pageSize,
        { enabled }
    );

export const useStockOutDetail = (id: string, enabled = true) =>
    useDetailQuery(
        STOCKOUT_QUERY_KEYS.detail(id),
        stockOutService.getDetail.bind(stockOutService),
        id,
        { enabled: !!id && enabled }
    );

export const useStockOutUpsert = () =>
    useUpdateMutation(
        (data: any) => stockOutService.upsert(data),
        [STOCKOUT_QUERY_KEYS.lists()]
    );

export const useStockOutInitControl = () => {
    return useQuery({
        queryKey: STOCKOUT_QUERY_KEYS.initControl(),
        queryFn: () => stockOutService.initControl(),
        staleTime: 5 * 60 * 1000, // Cache 5 minutes
        gcTime: 10 * 60 * 1000, // Keep in cache for 10 minutes
    });
};