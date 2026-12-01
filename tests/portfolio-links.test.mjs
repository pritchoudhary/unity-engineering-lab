import test from 'node:test';
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {experimentRoutes, experimentUrl, portfolioHref} from '../lib/portfolio-links.mjs';

test('every current project has a distinct registered custom-domain route', () => {
  const source = readFileSync(new URL('../lib/projects.ts', import.meta.url), 'utf8');
  const slugs = [...source.matchAll(/slug:\s*['"]([^'"]+)['"]/g)].map(m => m[1]);
  assert.ok(slugs.length >= 21);
  assert.deepEqual(Object.keys(experimentRoutes).sort(), slugs.sort());
  assert.equal(new Set(Object.values(experimentRoutes)).size, slugs.length);
  for (const slug of slugs) {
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
  assert.equal(portfolioHref('/#experiments',true),'https://www.pritishchoudhary.com/engineeringlab');
});
