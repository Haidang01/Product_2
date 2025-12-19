export const removeCommas = (str: string | number): string => {
    if (typeof str !== 'string') return String(str);
    return str.replace(/,/g, '');
};

export const parseNumber = (str: string | number): number => {
    const cleanString = removeCommas(str);
    return parseFloat(cleanString) || 0;
};