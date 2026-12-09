/**
 * Peças de desenho repetidas nas fachadas (janelas, floreiras, a borda em vieira dos toldos), no sistema de
 * coordenadas das fachadas (`w × 560`, chão em y = 560). As janelas acesas empurram a luz para `luzes`.
 */

export function janelaArco(x: number, y: number, w: number, h: number, acesa: boolean, luzes: string[], moldura = '#F6E7D2'): string {
  const d = `M${x} ${y + h}V${y + w / 2}a${w / 2} ${w / 2} 0 0 1 ${w} 0V${y + h}z`;
  if (acesa) luzes.push(`<path d="${d}" fill="url(#ms-luz-quente)"/><path d="M${x + w / 2} ${y + 6}V${y + h}M${x} ${y + h * 0.6}H${x + w}" stroke="#B5762A" stroke-opacity=".5" stroke-width="4"/>`);
  return `<path d="${d}" class="vidro"/><path d="${d}" fill="url(#ms-reflexo)"/><path d="${d}" fill="none" stroke="${moldura}" stroke-width="6"/>
    <path d="M${x + w / 2} ${y + 6}V${y + h}M${x} ${y + h * 0.6}H${x + w}" stroke="${moldura}" stroke-width="4"/>
    <rect x="${x - 8}" y="${y + h}" width="${w + 16}" height="9" rx="2" fill="${moldura}"/>`;
}

export function janelaReta(x: number, y: number, w: number, h: number, acesa: boolean, luzes: string[], moldura = '#F6E7D2', cortina: string | null = null): string {
  const pano = cortina ? `<path d="M${x} ${y}h${w * 0.3}q-6 ${h * 0.5} 0 ${h}h-${w * 0.3}z" fill="${cortina}"/>` : '';
  if (acesa) luzes.push(`<rect x="${x}" y="${y}" width="${w}" height="${h}" fill="url(#ms-luz-quente)"/>${cortina ? pano.replace('/>', ' opacity=".85"/>') : ''}`);
  return `<rect x="${x}" y="${y}" width="${w}" height="${h}" class="vidro"/><rect x="${x}" y="${y}" width="${w}" height="${h}" fill="url(#ms-reflexo)"/>
    ${pano}
    <rect x="${x}" y="${y}" width="${w}" height="${h}" fill="none" stroke="${moldura}" stroke-width="5"/>
    <path d="M${x + w / 2} ${y}V${y + h}" stroke="${moldura}" stroke-width="3.5"/>
    <rect x="${x - 6}" y="${y + h}" width="${w + 12}" height="8" rx="2" fill="${moldura}"/>`;
}

export function floreira(x: number, y: number, w: number, cores = ['#E8506B', '#F2B33D', '#FF8FA8']): string {
  return `<rect x="${x}" y="${y}" width="${w}" height="12" rx="2" fill="#6B3A22"/>`
    + Array.from({ length: Math.floor(w / 9) }, (_, i) =>
      `<circle cx="${x + 5 + i * 9}" cy="${y - 2 - (i % 2) * 3}" r="5" fill="${i % 3 ? '#5E8C4A' : '#4C7A3C'}"/><circle cx="${x + 5 + i * 9}" cy="${y - 6 - (i % 2) * 3}" r="3" fill="${cores[i % cores.length]}"/>`).join('');
}

export function vieira(x: number, y: number, w: number, n: number, padrao: string): string {
  const passo = w / n;
  let d = `M${x} ${y}`;
  for (let i = 0; i < n; i++) d += `q${passo / 2} ${passo * 0.7} ${passo} 0`;
  return `<path d="${d}z" fill="url(#${padrao})"/>`;
}
