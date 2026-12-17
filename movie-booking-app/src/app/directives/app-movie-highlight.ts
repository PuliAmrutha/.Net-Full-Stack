import { Directive, ElementRef, HostListener, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appAppMovieHighlight]',
  standalone: true,
})
export class AppMovieHighlight {
  constructor(
    private el: ElementRef,
    private render: Renderer2,
  ) {}

  @HostListener('mouseenter')
  onMouseEnter() {
    this.render.setStyle(this.el.nativeElement, 'background-color', 'yellow');

    this.render.setStyle(this.el.nativeElement, 'color', 'red');
  }

  @HostListener('mouseleave')
  onMouseLeave() {
    this.render.setStyle(this.el.nativeElement, 'background-color', 'white');

    this.render.setStyle(this.el.nativeElement, 'color', 'black');
  }
}
