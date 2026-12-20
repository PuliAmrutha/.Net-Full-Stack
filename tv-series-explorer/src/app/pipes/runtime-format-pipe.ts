
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'runtimeFormat',
  standalone: true
})
export class RuntimeFormatPipe implements PipeTransform {

  transform(value: number | null): string {

    if (value === null || value === undefined) {
      return 'Not Available';
    }

    if (value < 60) {
      return `${value} mins`;
    }

    const hours = Math.floor(value / 60);
    const minutes = value % 60;

    if (minutes === 0) {
      return `${hours} hrs`;
    }

    return `${hours} hr ${minutes} mins`;
  }
}
