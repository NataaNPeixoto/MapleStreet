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
import { noah } from './noah';
import { oliver } from './oliver';
import { presidente } from './presidente';
import { priya } from './priya';
import { programadora } from './programadora';
import { proprietario } from './proprietario';
import { recepcionista } from './recepcionista';
import { theo } from './theo';
import { assistente } from './assistente';
import { cinefila } from './cinefila';
import { estagiario } from './estagiario';
import { hospede } from './hospede';
import { inquilino } from './inquilino';
import { medico } from './medico';
import { moradora } from './moradora';
import { socia } from './socia';

/**
 * Os dois protagonistas (Lia e Noah, entrega 20, ADR 021), os personagens fixos e os figurantes da Maple Street (A2), da Maple Avenue (B1) e da Maple Heights (B2), e o
 * elenco exclusivo do B1 e do B2 (entrega 19, ADR 020): um personagem novo por lugar, no lugar dos que se repetiam.
 */
export const ELENCO: FichaDePersonagem[] = [
  lia, noah, oliver, grace, theo, priya, marcus,
  garcom, farmaceutico, colega, chefe, caixa, bilheteiro,
  recepcionista, entrevistador, enfermeira, proprietario,
  editora, presidente, gerente, programadora,
  hospede, assistente, medico, inquilino,
  estagiario, moradora, socia, cinefila,
];

export function obterFicha(codigo: string): FichaDePersonagem | undefined {
  return ELENCO.find(ficha => ficha.codigo === codigo);
}
