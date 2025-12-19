import CryptoJS from 'crypto-js'

const SECRET_KEY = import.meta.env.VITE_CRYPTO_SECRET || 'hd-product-secret-key'

/**
 * Encrypt data using AES
 */
export function encrypt(data: string): string {
  try {
    return CryptoJS.AES.encrypt(data, SECRET_KEY).toString()
  } catch (error) {
    console.error('Encryption error:', error)
    return data
  }
}

/**
 * Decrypt data using AES
 */
export function decrypt(encryptedData: string): string {
  try {
    if (!encryptedData || typeof encryptedData !== 'string') {
      throw new Error('Invalid encrypted data')
    }

    const bytes = CryptoJS.AES.decrypt(encryptedData, SECRET_KEY)
    let decrypted = bytes.toString(CryptoJS.enc.Utf8)

    if (!decrypted) {
      throw new Error('Decryption resulted in empty string')
    }

    // Nếu dữ liệu bị bao bởi dấu ngoặc kép thì loại bỏ luôn
    return decrypted.replace(/^"|"$/g, '')
  } catch (error) {
    console.error('Decryption error:', error)
    return ''
  }
}

/**
 * Generate a random string
 */
export function generateRandomString(length: number = 16): string {
  const chars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789'
  let result = ''
  for (let i = 0; i < length; i++) {
    result += chars.charAt(Math.floor(Math.random() * chars.length))
  }
  return result
}

/**
 * Hash password using SHA256
 */
export function hashPassword(password: string): string {
  return CryptoJS.SHA256(password).toString()
}
