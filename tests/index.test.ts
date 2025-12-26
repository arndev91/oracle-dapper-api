import { IndexController } from '../src/controllers/index';
import { IndexService } from '../src/services/index';

describe('IndexController', () => {
    let controller: IndexController;
    let service: IndexService;

    beforeEach(() => {
        service = new IndexService();
        controller = new IndexController(service);
    });

    it('should create an instance of IndexController', () => {
        expect(controller).toBeDefined();
    });

    // Add more tests for controller methods here
});

describe('IndexService', () => {
    let service: IndexService;

    beforeEach(() => {
        service = new IndexService();
    });

    it('should create an instance of IndexService', () => {
        expect(service).toBeDefined();
    });

    // Add more tests for service methods here
});