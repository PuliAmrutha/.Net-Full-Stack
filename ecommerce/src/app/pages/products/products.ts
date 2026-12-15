// import { productData } from './../../Models/productsData';
import { productData } from '../../Models/productsData';
import { Component ,inject} from '@angular/core';
import { ProductType } from '../../Types/productsType';
import { ActivatedRoute } from '@angular/router';
@Component({
  selector: 'app-products',
  imports: [],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products {
  ActivatedRoute:any;
  paramsId:any;
  allProducts=productData;
  productDetails:ProductType|any;
  constructor(){
    this.ActivatedRoute=inject(ActivatedRoute)
    this.paramsId=this.ActivatedRoute.snapshot
    this.paramsId=Number(this.paramsId.params.id)
    productData.map((item)=>{
      if(item.id== this.paramsId){
        this.productDetails=item;
      }
    })
  }
  applyFilters() {
  const { min, max } = this.ActivatedRoute.snapshot.queryParams;

  this.allProducts = this.allProducts.filter((item) => {
    if (Number(item.price) >= Number(min) &&
        Number(item.price) <= Number(max)) {
      return true;
    } else {
      return false;
    }
  });
}
}
