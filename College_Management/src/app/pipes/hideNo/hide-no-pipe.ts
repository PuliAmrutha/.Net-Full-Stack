import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'hideNo',
})
export class HideNoPipe implements PipeTransform {
  transform(value: unknown, ...args: unknown[]): unknown {
    let substr=""+value+"".at.toString();
    substr=substr.substring(5,10);
    return "*".repeat(6).concat(substr);
  }
}
