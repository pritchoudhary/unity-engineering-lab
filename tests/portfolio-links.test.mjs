import test from 'node:test';
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {experimentRoutes, pendingNativePages, experimentUrl, portfolioHref} from '../lib/portfolio-links.mjs';

test('every project has a registered route or an explicit pending native page', () => {
  const source = readFileSync(new URL('../lib/projects.ts', import.meta.url), 'utf8');
  const slugs = [...source.matchAll(/slug:\s*['"]([^'"]+)['"]/g)].map(m => m[1]);
  assert.ok(slugs.length >= 21);
  assert.deepEqual([...Object.keys(experimentRoutes),...pendingNativePages].sort(), slugs.sort());
  assert.equal(new Set(Object.values(experimentRoutes)).size, Object.keys(experimentRoutes).length);
  for (const slug of Object.keys(experimentRoutes)) {
    assert.match(experimentUrl(slug), /^https:\/\/www\.pritishchoudhary\.com\/unityengineeringlab-[a-z]+$/);
    assert.equal(portfolioHref(`/projects/${slug}/`, true), experimentUrl(slug));
    assert.equal(portfolioHref(`/projects/${slug}`, true), experimentUrl(slug));
  }
});
test('local previews remain local and unregistered destinations are preserved', () => {
  const local='/projects/spring-physics-lab/';
  assert.equal(portfolioHref(local), local);
  for (const href of ['#workbench', '/projects/future-lab/', '/projects/spring-physics-lab/?test=1', 'https://example.com/', '/about/']) assert.equal(portfolioHref(href, true), href);
  const objectHref={pathname:local};
  assert.equal(portfolioHref(objectHref,true),objectHref);
  assert.equal(experimentUrl('future-lab'),undefined);
  for (const slug of pendingNativePages) assert.equal(portfolioHref(`/projects/${slug}/`,true),`/projects/${slug}/`);
  assert.equal(portfolioHref('/#experiments',true),'https://www.pritishchoudhary.com/engineeringlab');
});
