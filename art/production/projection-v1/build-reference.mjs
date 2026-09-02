import { readFileSync, writeFileSync, mkdirSync } from 'node:fs';
import { drawGuide } from './projection.mjs';
const root = new URL('./', import.meta.url);
const manifest=JSON.parse(readFileSync(new URL('manifest.json',root),'utf8'));
mkdirSync(new URL('guides/',root),{recursive:true});
const escape=s=>s.replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('"','&quot;');
const cards=manifest.buildings.map(b=>{
  if(!b.layoutGuide) return `<article><h2>${escape(b.name)}</h2><p>Separater Perimeter · Logikanker 1×1</p><div class="wall">Mauersegmente, Ecken und Tor werden separat an derselben Kamera geprüft.</div><p>${escape(b.identity)}</p></article>`;
  const svg=drawGuide(...b.footprint,b.proposedMainMassHeight);
  writeFileSync(new URL(b.layoutGuide,root),svg);
  return `<article data-building="${b.type}"><h2>${escape(b.name)}</h2><p>${b.footprint.join('×')} Kacheln · Massenvorgabe H ${b.proposedMainMassHeight}</p><img width="1024" height="1024" src="${b.layoutGuide}" alt="Projektionslehre ${escape(b.name)}"><p>${escape(b.identity)}</p></article>`;
}).join('\n');
writeFileSync(new URL('comparison.html',root),`<!doctype html>
<html lang="de"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Stufe 1 – Winkel und Größenrelation</title>
<style>:root{color-scheme:dark;font:16px system-ui;background:#151d25;color:#e8edf2}body{margin:28px auto;padding:0 24px;max-width:1320px}h1{font-size:30px}header p{max-width:100ch;line-height:1.5}.notice{border-left:3px solid #dcaf70;padding:12px;background:#242e37}.grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:18px}article{border:1px solid #33414d;padding:14px;border-radius:8px}article:first-child{border-color:#dbb074}h2{font-size:18px;margin:0}article p{font-size:12px;color:#b4c6d0;line-height:1.5}img{width:100%;height:auto;display:block}.wall{min-height:220px;display:grid;place-content:center;color:#d1ba92;font-size:14px}a{color:#a4d9da}footer{margin:24px 0;line-height:1.5}@media(max-width:900px){.grid{grid-template-columns:repeat(2,minmax(0,1fr))}}@media(max-width:500px){.grid{grid-template-columns:1fr}}</style>
<header><h1>Erst die gesamte Stufe 1</h1><p>Identische Projektion: 30° Neigung / −45° Drehung · 112 Pixel je Welteinheit · gleicher Bodenanker. Das HQ erhält die größte Baufläche und die stärkste Gebäudemasse.</p><p class="notice"><strong>Technische Maß- und Winkellehren, keine Gebäudegrafiken.</strong> Blau: echte Baufläche aus config.ts. Gold: vorgeschlagene Hülle der Hauptmasse. Die unterschiedlichen Größen werden nicht auf gleiche Bildfüllung vergrößert. Detailgestaltung und Gebäudekörper fehlen noch.</p></header>
<main class="grid">${cards}</main><footer>Alle 14 Gebäudetypen bleiben im Status „Geometrie und Grafik offen“. Keine Freigabe der bisherigen Rasterbilder. Stufe 2 bleibt gesperrt, bis die gesamte erste Reihe geprüft ist. <a href="README.md">Produktionsregeln und Grenzen</a> · <a href="manifest.json">Statusliste</a></footer></html>`);
console.log('Wrote 13 calibration SVGs and 14-entry review page; no game art generated.');
