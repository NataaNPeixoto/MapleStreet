/**
 * Elementos fixos do cenário de cada tema (marcação estática), estilizados em `historia.css`
 * pela classe `palco-<tema>` e pelos elementos `cenario-*`. O móvel da frente (balcão ou mesa)
 * fica entre os personagens da direita e o protagonista.
 */
export const CENARIOS: Record<string, string> = {
  cafe: `
    <div class="cenario-janela"></div>
    <div class="cenario-quadro"><b>MAPLE CAFÉ</b>cinnamon latte $4<br>black coffee $3<br>lemon tea $3</div>
    <div class="cenario-balcao"></div>`,
  restaurante: `
    <div class="cenario-janela-noite"><i class="cenario-lua"></i></div>
    <div class="cenario-molduras"><i></i><i></i></div>
    <div class="cenario-luminaria"></div>
    <div class="cenario-mesa"><i class="cenario-vela"></i></div>`,
  saude: `
    <div class="cenario-cruz"></div>
    <div class="cenario-prateleiras"><i></i><i></i><i></i></div>
    <div class="cenario-balcao-farmacia"></div>`,
  trabalho: `
    <div class="cenario-janelao"></div>
    <div class="cenario-postits"><i></i><i></i><i></i><i></i><i></i></div>
    <div class="cenario-mesa-trabalho"><i class="cenario-monitor"></i></div>`,
};
