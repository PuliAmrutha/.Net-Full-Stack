import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'hideEmail',
})
export class HideEmailPipe implements PipeTransform {
  transform(value: string, ...args: unknown[]): unknown {
    let sub=value.charAt(0);
    let len=value.length-11
    return sub+"*".repeat(len).concat("@gmail.com")
  }
}
