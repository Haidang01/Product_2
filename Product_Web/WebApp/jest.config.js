module.exports = {
  preset: 'ts-jest',
  testEnvironment: 'jsdom',
  roots: ['<rootDir>/src3'],
  testMatch: [
    '<rootDir>/src3/**/__tests__/**/*.{js,jsx,ts,tsx}',
    '<rootDir>/src3/**/*.(test|spec).{js,jsx,ts,tsx}',
  ],
  transform: {
    '^.+\\.(ts|tsx)$': 'ts-jest',
    '^.+\\.(js|jsx)$': 'babel-jest',
  },
  transformIgnorePatterns: [
    'node_modules/(?!(.*\\.mjs$|@testing-library|@tanstack))',
  ],
  moduleNameMapping: {
    '^@/(.*)$': '<rootDir>/src3/$1',
    '^@/app/(.*)$': '<rootDir>/src3/app/$1',
    '^@/shared/(.*)$': '<rootDir>/src3/shared/$1',
    '^@/features/(.*)$': '<rootDir>/src3/features/$1',
    '^@/assets/(.*)$': '<rootDir>/src3/assets/$1',
    '^@/styles/(.*)$': '<rootDir>/src3/styles/$1',
    '\\.(css|less|scss|sass)$': 'identity-obj-proxy',
    '\\.(jpg|jpeg|png|gif|eot|otf|webp|svg|ttf|woff|woff2|mp4|webm|wav|mp3|m4a|aac|oga)$':
      '<rootDir>/src3/__mocks__/fileMock.js',
  },
  setupFilesAfterEnv: ['<rootDir>/src3/setupTests.ts'],
  collectCoverageFrom: [
    'src3/**/*.{ts,tsx}',
    '!src3/**/*.d.ts',
    '!src3/**/*.stories.{ts,tsx}',
    '!src3/**/*.test.{ts,tsx}',
    '!src3/**/*.spec.{ts,tsx}',
    '!src3/main.tsx',
    '!src3/vite-env.d.ts',
    '!src3/**/__tests__/**',
    '!src3/**/__mocks__/**',
  ],
  coverageReporters: ['text', 'lcov', 'html'],
  coverageDirectory: 'coverage',
  coverageThreshold: {
    global: {
      branches: 70,
      functions: 70,
      lines: 70,
      statements: 70,
    },
  },
  testTimeout: 10000,
  verbose: true,
  clearMocks: true,
  restoreMocks: true,
  resetMocks: true,
  globals: {
    'ts-jest': {
      tsconfig: {
        jsx: 'react-jsx',
      },
    },
  },
  moduleFileExtensions: ['ts', 'tsx', 'js', 'jsx', 'json', 'node'],
  watchPlugins: [
    'jest-watch-typeahead/filename',
    'jest-watch-typeahead/testname',
  ],
};
