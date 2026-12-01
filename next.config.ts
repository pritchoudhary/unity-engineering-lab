import type { NextConfig } from "next";
const config: NextConfig = { output: "export", trailingSlash: true, env: { NEXT_PUBLIC_PORTFOLIO_LINKS: process.env.LAB_EMBED_MIRROR === "1" ? "1" : "0" } };
export default config;
