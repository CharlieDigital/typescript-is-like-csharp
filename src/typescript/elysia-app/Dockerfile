FROM oven/bun:1 AS app
WORKDIR /app
COPY package.json bun.lock* ./
RUN bun install --frozen-lockfile
COPY src ./src
EXPOSE 3003
CMD ["bun", "src/index.ts"]
