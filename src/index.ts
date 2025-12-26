import express from 'express';
import { IndexController } from './controllers/index';

const app = express();
const port = process.env.PORT || 3000;

app.use(express.json());

const indexController = new IndexController();

app.get('/items', indexController.getAll.bind(indexController));
app.get('/items/:id', indexController.getById.bind(indexController));
app.post('/items', indexController.create.bind(indexController));
app.put('/items/:id', indexController.update.bind(indexController));
app.delete('/items/:id', indexController.delete.bind(indexController));

app.listen(port, () => {
    console.log(`Server is running on http://localhost:${port}`);
});