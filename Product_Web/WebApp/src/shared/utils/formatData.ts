import _ from 'lodash'
export const formatNumber = (input: string): string => {
  if (!input) return ''

  // 1. Chỉ giữ số, dấu '.' và '-'
  let sanitized = input.replace(/[^0-9.-]/g, '')

  // 2. Chỉ cho phép duy nhất một dấu '-'
  if (sanitized.includes('-')) {
    sanitized = sanitized.replace(/(?!^)-/g, '') // loại bỏ dấu '-' nếu không nằm ở đầu
  }

  // 3. Chỉ cho phép duy nhất một dấu '.'
  const parts = sanitized.split('.')
  if (parts.length > 2) {
    sanitized = parts[0] + '.' + parts.slice(1).join('')
  }

  // 4. Tách phần nguyên và phần thập phân
  const [integerPart = '', decimalPart] = sanitized.split('.')

  // Format phần nguyên với dấu ","
  const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',')

  // Nếu kết thúc bằng '.' giữ nguyên
  if (sanitized.endsWith('.')) {
    return (sanitized.startsWith('-') ? '-' : '') + formattedInteger + '.'
  }

  // Ghép phần nguyên + phần thập phân
  return decimalPart !== undefined
    ? (sanitized.startsWith('-') ? '-' : '') +
        formattedInteger +
        '.' +
        decimalPart
    : (sanitized.startsWith('-') ? '-' : '') + formattedInteger
}

// Clean dữ liệu cuối khi blur
export const cleanFinalFormat = (input: string): string => {
  if (!input) return ''

  const isNegative = input.startsWith('-')
  const cleanInput = input.replace(/[^0-9.]/g, '') // giữ lại số và dấu '.'

  const [integerPart = '', decimalPart] = cleanInput.split('.')

  // Format phần nguyên
  const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',')

  // Nếu không có phần thập phân
  if (!decimalPart) {
    return (isNegative ? '-' : '') + formattedInteger
  }

  // Loại bỏ số 0 thừa ở cuối phần thập phân
  const trimmedDecimal = decimalPart.replace(/0+$/, '')

  // Nếu không còn số thập phân sau khi trim
  return trimmedDecimal.length === 0
    ? (isNegative ? '-' : '') + formattedInteger
    : (isNegative ? '-' : '') + formattedInteger + '.' + trimmedDecimal
}

export function convertArrayKeysToCamelCase<T extends object>(arr: T[]): T[] {
  if (!Array.isArray(arr)) return []

  return arr.map(
    item => _.mapKeys(item, (_value, key: string) => _.camelCase(key)) as T
  )
}
