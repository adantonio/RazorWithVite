import { defineConfig } from "vite";

export default defineConfig({
  build: {
    lib: {
      entry: "assets/index.js",
      name: "razorwithvite",
    },
    outDir: "wwwroot/assets",
    emptyOutDir: true,
    minify: true,
    rollupOptions: {
      output: {
        entryFileNames: "[name].js",
        assetFileNames: "[name].[ext]",
      },
    },
  },
  css: {
    preprocessorOptions: {
      additionalData: `@use "@/assets/scss/variables.scss" as *;`,
    },
  },
});
