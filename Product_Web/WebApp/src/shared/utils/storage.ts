/**
 * Local Storage utilities with type safety and error handling
 */

export const storage = {
  /**
   * Get item from localStorage
   */
  get<T = any>(key: string): T | null {
    try {
      const item = localStorage.getItem(key);
      if (item === null) return null;
      return JSON.parse(item);
    } catch (error) {
      console.error(`Error getting item from localStorage:`, error);
      return null;
    }
  },

  /**
   * Set item to localStorage
   */
  set<T = any>(key: string, value: T): boolean {
    try {
      localStorage.setItem(key, JSON.stringify(value));
      return true;
    } catch (error) {
      console.error(`Error setting item to localStorage:`, error);
      return false;
    }
  },

  /**
   * Remove item from localStorage
   */
  remove(key: string): boolean {
    try {
      localStorage.removeItem(key);
      return true;
    } catch (error) {
      console.error(`Error removing item from localStorage:`, error);
      return false;
    }
  },

  /**
   * Clear all localStorage
   */
  clear(): boolean {
    try {
      localStorage.clear();
      return true;
    } catch (error) {
      console.error(`Error clearing localStorage:`, error);
      return false;
    }
  },

  /**
   * Check if key exists in localStorage
   */
  has(key: string): boolean {
    return localStorage.getItem(key) !== null;
  },

  /**
   * Get all keys from localStorage
   */
  keys(): string[] {
    return Object.keys(localStorage);
  },
};

/**
 * Session Storage utilities with type safety and error handling
 */
export const sessionStorage = {
  /**
   * Get item from sessionStorage
   */
  get<T = any>(key: string): T | null {
    try {
      const item = window.sessionStorage.getItem(key);
      if (item === null) return null;
      return JSON.parse(item);
    } catch (error) {
      console.error(`Error getting item from sessionStorage:`, error);
      return null;
    }
  },

  /**
   * Set item to sessionStorage
   */
  set<T = any>(key: string, value: T): boolean {
    try {
      window.sessionStorage.setItem(key, JSON.stringify(value));
      return true;
    } catch (error) {
      console.error(`Error setting item to sessionStorage:`, error);
      return false;
    }
  },

  /**
   * Remove item from sessionStorage
   */
  remove(key: string): boolean {
    try {
      window.sessionStorage.removeItem(key);
      return true;
    } catch (error) {
      console.error(`Error removing item from sessionStorage:`, error);
      return false;
    }
  },

  /**
   * Clear all sessionStorage
   */
  clear(): boolean {
    try {
      window.sessionStorage.clear();
      return true;
    } catch (error) {
      console.error(`Error clearing sessionStorage:`, error);
      return false;
    }
  },

  /**
   * Check if key exists in sessionStorage
   */
  has(key: string): boolean {
    return window.sessionStorage.getItem(key) !== null;
  },

  /**
   * Get all keys from sessionStorage
   */
  keys(): string[] {
    return Object.keys(window.sessionStorage);
  },
};
