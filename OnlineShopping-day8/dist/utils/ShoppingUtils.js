export var ShoppingUtils;
(function (ShoppingUtils) {
    function calculateDiscount(price, discountPercentage) {
        return (price * discountPercentage) / 100;
    }
    ShoppingUtils.calculateDiscount = calculateDiscount;
    function calculateTotal(price, quantity) {
        return price * quantity;
    }
    ShoppingUtils.calculateTotal = calculateTotal;
    function generateOrderId() {
        return "ORD" + Date.now();
    }
    ShoppingUtils.generateOrderId = generateOrderId;
})(ShoppingUtils || (ShoppingUtils = {}));
//# sourceMappingURL=ShoppingUtils.js.map