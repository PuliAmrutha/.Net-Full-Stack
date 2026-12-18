import { Directive, ElementRef, Input, OnChanges, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]',
  standalone: true,
})
export class TrendingMovieDirective implements OnChanges {
  @Input('movieRatings') rating: number = 0;
  constructor(private el: ElementRef,private renderer: Renderer2) {
  }
  ngOnChanges(){
    if(this.rating>=8.5){
      this.el.nativeElement.style.border="3px solid black"
    }
    else{
      this.renderer.setStyle(this.el.nativeElement, 'border', '4px solid gold');
    }
  }
}
