export interface User {
    id: number;
    name: string;
    email: string;
    password: string;
}

export interface Product {
    id: number;
    name: string;
    description: string;
    price: number;
    stock: number;
}

export interface Order {
    id: number;
    userId: number;
    productIds: number[];
    totalAmount: number;
    orderDate: Date;
}