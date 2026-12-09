import type { FichaDePersonagem } from '../tipos';
import { bilheteiro } from './bilheteiro';
import { caixa } from './caixa';
import { chefe } from './chefe';
import { colega } from './colega';
import { editora } from './editora';
import { enfermeira } from './enfermeira';
import { entrevistador } from './entrevistador';
import { farmaceutico } from './farmaceutico';
import { garcom } from './garcom';
import { gerente } from './gerente';
import { grace } from './grace';
import { lia } from './lia';
import { marcus } from './marcus';
import { oliver } from './oliver';
import { presidente } from './presidente';
import { priya } from './priya';
import { programadora } from './programadora';
import { proprietario } from './proprietario';
import { recepcionista } from './recepcionista';
import { theo } from './theo';

/** Os seis personagens fixos e os figurantes da Maple Street (A2), da Maple Avenue (B1) e da Maple Heights (B2). */
export const ELENCO: FichaDePersonagem[] = [
  lia, oliver, grace, theo, priya, marcus,
  garcom, farmaceutico, colega, chefe, caixa, bilheteiro,
  recepcionista, entrevistador, enfermeira, proprietario,
  editora, presidente, gerente, programadora,
];

export function obterFicha(codigo: string): FichaDePersonagem | undefined {
  return ELENCO.find(ficha => ficha.codigo === codigo);
}
