"use strict";
// let uname: string = "PuliAmrutha";
// console.log(uname);
// let age:number=20;
// console.log(age);
// let isActive:boolean=true;
// console.log(isActive);
// let obje={
//     name:"AmruthaReddy",
//     roll:"23481A12I9"
// }
// console.log(obje);
// // interface producttype{
// //     productname:string,
// //     productprice:number,
// //     productratings:number,
// // }
// // let productdetails:producttype={
// //     productname:"laptop",
// //     productprice:900,
// //     productratings:12,
// // }
// // console.log(productdetails);
// interface producttypes {
//     productname: string,
//     productprice: number,
//     productratings: number,
// }
// type myobject<T> = T;
// let productdetails: myobject<producttypes> = {
//     productname: "laptop",
//     productprice: 200,
//     productratings: 5,
// }
// console.log(productdetails);
// console.log(productdetails.productname);
// let arr:Array<number|string>=["ammu","puli","reddy",1,10000000]
// console.log(arr);
// let arr1:Array<any>=["ap",true,1]
// let un:unknown;
// un="ongole"
// console.log(un);
// class Demo {
//     title1: string = "Hello";
//     demomethod(): void {
//         console.log("Demo class");
// }
// }
// class Test extends Demo {
//     testmethod(): void {
//         console.log("test extends");
//     }
// }
// class project extends Test {
//     projectproperties(): void {
//         this.testmethod();
//         this.demomethod();
//         console.log("parent");
//     }
// }
// let t1:project=new project();
// t1.projectproperties();
class PaymentModel {
    paymentprocess() {
        console.log("payment success");
    }
}
class StatusModel {
    poststatus() {
        console.log("Status model success");
    }
}
class VoiceCallModel {
    calling() {
        console.log("test extends");
    }
    receiving() {
        console.log("receiving");
    }
}
class LocationShareModel {
    livelocationshare() {
        console.log("share your live");
    }
    currentlocationshare() {
        console.log("curernt location share");
    }
}
class StartApplication extends PaymentModel, StatusModel, VoiceCallModel, LocationShareModel {
    run() {
        console.log("Application is success!!");
    }
}
