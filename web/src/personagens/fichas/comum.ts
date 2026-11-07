export function sapatos(cor: string, corDaSola = '#FFFFFF'): string {
  return `
    <path d="M114 546 C112 530 130 524 150 526 C166 528 178 536 180 546 Z" fill="${cor}"/>
    <path d="M180 546 C182 536 194 528 210 526 C230 524 248 530 246 546 Z" fill="${cor}"/>
    <rect x="112" y="542" width="70" height="7" rx="3" fill="${corDaSola}"/><rect x="178" y="542" width="70" height="7" rx="3" fill="${corDaSola}"/>`;
}

export const CADARCOS =
  '<path d="M140 532 L152 530 M144 538 L156 536 M208 530 L220 532 M204 536 L216 538" stroke="#fff" stroke-width="2" stroke-linecap="round"/>';
