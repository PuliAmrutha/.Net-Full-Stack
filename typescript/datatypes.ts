let uname: string = "PuliAmrutha";
console.log(uname);
let age:number=20;
console.log(age);
let isActive:boolean=true;
console.log(isActive);
let obje={
    name:"AmruthaReddy",
    roll:"23481A12I9"
}
console.log(obje);

interface producttypes {
    productname: string,
    productprice: number,
    productratings: number,
}

type myobject<T> = T;

let productdetails: myobject<producttypes> = {
    productname: "laptop",
    productprice: 200,
    productratings: 5,
}

console.log(productdetails);
console.log(productdetails.productname);
let arr:Array<number|string>=["ammu","puli","reddy",1,10000000]
console.log(arr);
let arr1:Array<any>=["ap",true,1]
let un:unknown;
un="ongole"
console.log(un);
