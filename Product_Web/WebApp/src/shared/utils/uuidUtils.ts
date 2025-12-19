import { v4 as uuidv4, v1 as uuidv1, validate, version } from 'uuid';

/**
 * Tạo UUID v4 (ngẫu nhiên).
 * @returns {string} UUID v4
 */
export const generateUuidV4 = (): string => {
  return uuidv4();
};

/**
 * Tạo UUID v1 (dựa trên timestamp).
 * @returns {string} UUID v1
 */
export const generateUuidV1 = (): string => {
  return uuidv1();
};

/**
 * Kiểm tra một chuỗi có phải là UUID hợp lệ hay không.
 * @param {string} id - Chuỗi cần kiểm tra.
 * @returns {boolean} True nếu là UUID hợp lệ.
 */
export const isValidUuid = (id: string): boolean => {
  return validate(id);
};

/**
 * Kiểm tra phiên bản của một UUID.
 * @param {string} id - UUID cần kiểm tra.
 * @returns {number | null} Phiên bản UUID, hoặc null nếu không hợp lệ.
 */
export const getUuidVersion = (id: string): number | null => {
  if (!validate(id)) return null;
  return version(id);
};

/**
 * Tạo một danh sách các UUID ngẫu nhiên.
 * @param {number} count - Số lượng UUID cần tạo.
 * @returns {string[]} Danh sách UUID.
 */
export const generateUuidList = (count: number): string[] => {
  return Array.from({ length: count }, () => uuidv4());
};

/**
 * Lấy prefix từ UUID.
 * @param {string} id - UUID cần xử lý.
 * @param {number} length - Độ dài prefix cần lấy.
 * @returns {string} Prefix của UUID.
 */
export const getUuidPrefix = (id: string, length: number = 8): string => {
  if (!validate(id)) throw new Error('Invalid UUID');
  return id.slice(0, length);
};

/**
 * Tạo UUID v4 với prefix (hữu ích khi cần thêm thông tin định danh).
 * @param {string} prefix - Prefix cần thêm.
 * @returns {string} UUID với prefix.
 */
export const generatePrefixedUuid = (prefix: string): string => {
  return `${prefix}-${uuidv4()}`;
};

/**
 * So sánh hai UUID.
 * @param {string} uuid1 - UUID thứ nhất.
 * @param {string} uuid2 - UUID thứ hai.
 * @returns {boolean} True nếu hai UUID giống nhau.
 */
export const compareUuid = (uuid1: string, uuid2: string): boolean => {
  return uuid1 === uuid2;
};
