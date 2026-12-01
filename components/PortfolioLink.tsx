import NextLink from 'next/link';
import type { ComponentProps } from 'react';
import { portfolioHref } from '../lib/portfolio-links.mjs';

export default function PortfolioLink({href, target, prefetch, ...props}: ComponentProps<typeof NextLink>) {
  const destination = portfolioHref(href, process.env.NEXT_PUBLIC_PORTFOLIO_LINKS === '1');
  const leavesEmbed = destination !== href;
  return <NextLink {...props} href={destination} target={leavesEmbed ? '_top' : target} prefetch={leavesEmbed ? false : prefetch}/>;
}
