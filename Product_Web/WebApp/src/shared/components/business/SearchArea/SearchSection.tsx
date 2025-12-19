import { Box, Button, Skeleton } from '@mui/material'
import Toggle from 'react-toggle'
import {
  Controller,
  FieldValues,
  useForm,
  UseFormReturn,
} from 'react-hook-form'
import _ from 'lodash'
import { useTranslation } from 'react-i18next'
import { MRT_PaginationState } from 'material-react-table'
import { MdOutlineSearch } from 'react-icons/md'
import { useState, useMemo, useCallback, memo } from 'react'
import {
  HdsFormAutocompleteField,
  HdsFormInputField,
  HdsFormTextareaField,
} from '@shared/components'
import { HdsField } from '@shared/types'

export const generateSelectSectionOptions = (
  data: Record<string, unknown>[]
) => {
  return data
    ?.filter(x => x.searchVisible || x.searchVisible === undefined)
    ?.map(x => ({
      label: x.header as string,
      value: _.capitalize(x.accessorKey as string),
      type: x.type as string,
    }))
}

type SelectSearchType = {
  value: string
  label: string
  type: string
}

type SearchSectionProps = {
  fields?: HdsField[]
  selectOptions: SelectSearchType[]
  setPagination?: React.Dispatch<React.SetStateAction<MRT_PaginationState>>
  setSearchCriteria: React.Dispatch<React.SetStateAction<Record<string, any>>>
}

const SearchSection = ({
  selectOptions = [],
  setSearchCriteria,
  setPagination,
  fields,
}: SearchSectionProps) => {
  const [fieldType, setFieldType] = useState(selectOptions[0]?.type || '')
  const { t } = useTranslation()

  const comparisonOptions = [
    { value: 'Equal', label: t('comparison_options.equal') },
    { value: 'StartWith', label: t('comparison_options.start_with') },
    { value: 'EndWith', label: t('comparison_options.end_with') },
    { value: 'Like', label: t('comparison_options.like') },
    {
      value: 'GreaterOrEqual',
      label: t('comparison_options.greater_or_equal'),
    },
    { value: 'Greater', label: t('comparison_options.greater') },
    { value: 'LessOrEqual', label: t('comparison_options.less_or_equal') },
    { value: 'Less', label: t('comparison_options.less') },
  ]

  const form = useForm<UseFormReturn<FieldValues, unknown, undefined>>()

  const onSubmit = () => {
    const rawData = form.getValues()
    let result: Record<string, any> = {}

    if (fields && fields.length > 0) {
      Object.entries(rawData).forEach(([key, value], index) => {
        const i = index + 1
        result[`ItemCode${i}`] = key
        result[`Negation${i}`] = false
        result[`Comparison${i}`] = 'Equal'
        result[`ItemValue${i}`] = value
      })
    } else {
      result = rawData
    }

    setSearchCriteria?.(result)
    setPagination?.((prev: MRT_PaginationState) => ({ ...prev, pageIndex: 0 }))
  }

  const mappedOptions = useMemo(
    () =>
      selectOptions?.map(item => ({
        value: item.value,
        label: item.label,
      })) || [],
    [selectOptions]
  )

  const defaultValue = useMemo(
    () => mappedOptions[0]?.value || '',
    [mappedOptions]
  )
  const renderField = useCallback(
    (field: HdsField) => {
      switch (field.type) {
        case 'autocomplete':
          return (
            <HdsFormAutocompleteField
              form={form}
              field={field}
              onChangeEnd={field.onChange}
            />
          )
        case 'textarea':
          return <HdsFormTextareaField form={form} field={field} />
        default:
          return <HdsFormInputField form={form} field={field} />
      }
    },
    [form]
  )

  const handleSelectOption = useCallback(
    (value: string) => {
      const selectedOption = selectOptions.find(item => item.value === value)
      setFieldType(selectedOption?.type || '')
    },
    [selectOptions]
  )
  if (selectOptions.length === 0) return <SkeletonForm />

  return (
    <form id={'search-form'} onSubmit={form.handleSubmit(onSubmit)}>
      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          alignItems: 'center',
          gap: 2,
          width: '100%',
          minHeight: '50px',
          alignContent: 'center',
        }}
      >
        {Array.isArray(fields) && fields.length > 0 ? (
          fields.map((field, index) => (
            <Box key={index} sx={{ width: `${field.width}px` }}>
              {renderField(field)}
            </Box>
          ))
        ) : (
          <>
            <HdsFormAutocompleteField
              field={{
                property: `ItemCode1`,
                value: defaultValue,
                options: mappedOptions,

                type: 'autocomplete',
                width: '200px',
              }}
              onChangeEnd={handleSelectOption}
              form={form}
            />

            <Controller
              name={`Negation1`}
              control={form.control}
              defaultValue={false}
              render={({ field: { onChange, value } }) => (
                <Toggle
                  icons={{ checked: 'No', unchecked: null }}
                  defaultChecked={value === 'on'}
                  onChange={e => onChange(e.target.checked ? 'on' : '')}
                />
              )}
            />

            <HdsFormAutocompleteField
              field={{
                property: `Comparison1`,
                options: comparisonOptions,
                type: 'autocomplete',
                value: comparisonOptions[0]?.value as string | number,
                width: '180px',
              }}
              form={form}
            />

            <HdsFormInputField
              field={{
                property: 'ItemValue1',
                required: true,
                type: fieldType,
                value: '',
                width: '350px',
                placeholder: t('form.placeholder_search'),
              }}
              form={form}
            />
          </>
        )}
        <Button
          size='small'
          variant='contained'
          color='primary'
          type='submit'
          startIcon={<MdOutlineSearch />}
        >
          {t('button.quick_search')}
        </Button>
      </Box>
    </form>
  )
}

function SkeletonForm() {
  return (
    <Box
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        alignItems: 'center',
        gap: 2,
        width: '100%',
        height: '50px',
        alignContent: 'center',
      }}
    >
      <Skeleton variant='rectangular' width={200} height={40} />
      <Skeleton variant='circular' width={40} height={40} />
      <Skeleton variant='rectangular' width={180} height={40} />
      <Skeleton variant='rectangular' width={350} height={40} />
      <Button
        size='small'
        variant='contained'
        disabled
        startIcon={<MdOutlineSearch />}
      >
        <Skeleton variant='text' width={100} />
      </Button>
    </Box>
  )
}

export default memo(SearchSection)
