class Storage {
    items = [];
    addItem(item) {
        this.items.push(item);
        console.log("item added");
    }
    getItem(index) {
        return this.items[index];
    }
    getAllItems() {
        return this.items;
    }
}
export {};
//# sourceMappingURL=Storage.js.map