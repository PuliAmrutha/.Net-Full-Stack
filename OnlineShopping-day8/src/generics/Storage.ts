
export class Storage<T> {

    private items: T[] = [];

    // Add item
    addItem(item: T): void {
        this.items.push(item);
        console.log("Item added successfully");
    }

    // Get item using index
    getItem(index: number): T | undefined {
        return this.items[index];
    }

    // Get all items
    getAllItems(): T[] {
        return this.items;
    }
}
