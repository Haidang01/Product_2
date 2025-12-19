import {
  TextField,
  InputAdornment,
  IconButton,
  Box,
  Autocomplete,
  Chip,
  Paper,
} from '@mui/material';
import SearchIcon from '@mui/icons-material/Search';
import ClearIcon from '@mui/icons-material/Clear';
import FilterListIcon from '@mui/icons-material/FilterList';
import { useState, useEffect, ReactNode, KeyboardEvent } from 'react';

export interface SearchFilter {
  key: string;
  label: string;
  type: 'text' | 'select' | 'date' | 'daterange';
  options?: Array<{ label: string; value: any }>;
  value?: any;
}

interface SearchBoxProps {
  placeholder?: string;
  value?: string;
  onChange?: (value: string) => void;
  onSearch?: (value: string, filters?: Record<string, any>) => void;
  onClear?: () => void;
  filters?: SearchFilter[];
  showFilters?: boolean;
  loading?: boolean;
  suggestions?: string[];
  debounceMs?: number;
  actions?: ReactNode;
}

export const SearchBox = ({
  placeholder = 'Tìm kiếm...',
  value = '',
  onChange,
  onSearch,
  onClear,
  filters = [],
  showFilters = false,
  debounceMs = 300,
  actions,
}: SearchBoxProps) => {
  const [searchValue, setSearchValue] = useState(value);
  const [filterValues, setFilterValues] = useState<Record<string, any>>({});
  const [showFilterPanel, setShowFilterPanel] = useState(false);

  // Debounce search
  useEffect(() => {
    const timer = setTimeout(() => {
      if (onChange) {
        onChange(searchValue);
      }
    }, debounceMs);

    return () => clearTimeout(timer);
  }, [searchValue, onChange, debounceMs]);

  const handleSearch = () => {
    if (onSearch) {
      onSearch(searchValue, filterValues);
    }
  };

  const handleClear = () => {
    setSearchValue('');
    setFilterValues({});
    if (onClear) {
      onClear();
    }
  };

  const handleFilterChange = (filterKey: string, value: any) => {
    const newFilters = { ...filterValues, [filterKey]: value };
    setFilterValues(newFilters);

    if (onSearch) {
      onSearch(searchValue, newFilters);
    }
  };

  const handleKeyPress = (event: KeyboardEvent<HTMLInputElement>) => {
    if (event.key === 'Enter') {
      handleSearch();
    }
  };

  const activeFiltersCount = Object.values(filterValues).filter(
    v => v !== undefined && v !== null && v !== ''
  ).length;

  return (
    <Box>
      <Box sx={{ display: 'flex', gap: 1, alignItems: 'center', mb: showFilterPanel ? 2 : 0 }}>
        <TextField
          fullWidth
          placeholder={placeholder}
          value={searchValue}
          onChange={e => setSearchValue(e.target.value)}
          onKeyDown={handleKeyPress}
          InputProps={{
            startAdornment: (
              <InputAdornment position='start'>
                <SearchIcon color='action' />
              </InputAdornment>
            ),
            endAdornment: (
              <InputAdornment position='end'>
                {searchValue && (
                  <IconButton size='small' onClick={handleClear}>
                    <ClearIcon />
                  </IconButton>
                )}
              </InputAdornment>
            ),
          }}
        />

        {showFilters && filters.length > 0 && (
          <IconButton
            onClick={() => setShowFilterPanel(!showFilterPanel)}
            color={showFilterPanel || activeFiltersCount > 0 ? 'primary' : 'default'}
            sx={{ position: 'relative' }}
          >
            <FilterListIcon />
            {activeFiltersCount > 0 && (
              <Chip
                label={activeFiltersCount}
                size='small'
                color='primary'
                sx={{
                  position: 'absolute',
                  top: -8,
                  right: -8,
                  minWidth: 20,
                  height: 20,
                  fontSize: '0.75rem',
                }}
              />
            )}
          </IconButton>
        )}

        {actions}
      </Box>

      {/* Filter Panel */}
      {showFilterPanel && filters.length > 0 && (
        <Paper sx={{ p: 2, mb: 2 }}>
          <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 2 }}>
            {filters.map(filter => (
              <Box key={filter.key} sx={{ minWidth: 200 }}>
                {filter.type === 'select' ? (
                  <Autocomplete
                    options={filter.options || []}
                    getOptionLabel={option => option.label}
                    value={
                      filter.options?.find(opt => opt.value === filterValues[filter.key]) || null
                    }
                    onChange={(_, newValue) => handleFilterChange(filter.key, newValue?.value)}
                    renderInput={params => (
                      <TextField {...params} label={filter.label} size='small' />
                    )}
                  />
                ) : filter.type === 'date' ? (
                  <TextField
                    label={filter.label}
                    type='date'
                    size='small'
                    value={filterValues[filter.key] || ''}
                    onChange={e => handleFilterChange(filter.key, e.target.value)}
                    InputLabelProps={{ shrink: true }}
                  />
                ) : (
                  <TextField
                    label={filter.label}
                    size='small'
                    value={filterValues[filter.key] || ''}
                    onChange={e => handleFilterChange(filter.key, e.target.value)}
                  />
                )}
              </Box>
            ))}
          </Box>

          {activeFiltersCount > 0 && (
            <Box sx={{ mt: 2, display: 'flex', gap: 1, flexWrap: 'wrap' }}>
              {Object.entries(filterValues).map(([key, value]) => {
                if (!value) return null;
                const filter = filters.find(f => f.key === key);
                if (!filter) return null;

                let displayValue = value;
                if (filter.type === 'select' && filter.options) {
                  const option = filter.options.find(opt => opt.value === value);
                  displayValue = option?.label || value;
                }

                return (
                  <Chip
                    key={key}
                    label={`${filter.label}: ${displayValue}`}
                    onDelete={() => handleFilterChange(key, '')}
                    size='small'
                    variant='outlined'
                  />
                );
              })}
            </Box>
          )}
        </Paper>
      )}
    </Box>
  );
};
