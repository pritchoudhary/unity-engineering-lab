export const portfolioOrigin: string;
export const experimentRoutes: Readonly<Record<string, string>>;
export function experimentUrl(slug: string): string | undefined;
export function portfolioHref<T>(href: T, published?: boolean): T | string;

export const pendingNativePages: readonly string[];
