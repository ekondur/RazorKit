module.exports = {
    ci: {
        collect: {
            staticDistDir: process.env.DOCS_SITE || "site",
            url: ["http://localhost/", "http://localhost/playground/"],
            numberOfRuns: 3,
            settings: {
                chromeFlags: "--headless --disable-dev-shm-usage" + (process.env.LH_FLAGS || ""),
                onlyCategories: ["performance", "accessibility", "seo"],
                blockedUrlPatterns: ["*googletagmanager.com/*", "*google-analytics.com/*", "*api.github.com/*"]
            }
        },
        assert: {
            assertions: {
                "categories:performance": ["warn", {minScore: 0.85}],
                "categories:accessibility": ["error", {minScore: 0.95}],
                "categories:seo": ["error", {minScore: 0.95}]
            }
        },
        upload: {target: "filesystem", outputDir: "artifacts/lighthouse"}
    }
};
