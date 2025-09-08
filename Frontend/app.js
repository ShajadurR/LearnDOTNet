const apiBase = "http://localhost:5038/v1/api";
let currentView = "categories"; // "categories" or "products"
let pageNumber = 1;
const pageSize = 6;
let totalPages = 1;

// DOM Elements
const cardsContainer = document.getElementById("cardsContainer");
const searchInput = document.getElementById("searchInput");
const addBtn = document.getElementById("addBtn");
const prevPageBtn = document.getElementById("prevPage");
const nextPageBtn = document.getElementById("nextPage");
const pageInfo = document.getElementById("pageInfo");

// Navigation
document.getElementById("categoriesBtn").addEventListener("click", () => {currentView="categories"; pageNumber=1; loadData();});
document.getElementById("productsBtn").addEventListener("click", () => {currentView="products"; pageNumber=1; loadData();});
document.getElementById("homeBtn").addEventListener("click", () => {currentView="categories"; pageNumber=1; loadData();});

// Pagination
prevPageBtn.addEventListener("click", () => {if(pageNumber>1){pageNumber--; loadData();}});
nextPageBtn.addEventListener("click", () => {if(pageNumber<totalPages){pageNumber++; loadData();}});

// Search
searchInput.addEventListener("input", () => {pageNumber=1; loadData();});

// Load Data
async function loadData() {
    cardsContainer.innerHTML = "Loading...";
    const search = searchInput.value.trim();
    try {
        const res = await fetch(`${apiBase}/${currentView}?pageNumber=${pageNumber}&pageSize=${pageSize}&search=${encodeURIComponent(search)}`);
        const json = await res.json();
        if (!json.success) throw new Error(json.message || "Error loading data");
        
        const data = json.data;
        totalPages = data.totalPages;
        pageInfo.textContent = `Page ${pageNumber} of ${totalPages}`;
        renderCards(data.items);
    } catch (err) {
        cardsContainer.innerHTML = `<p class="text-red-500">${err.message}</p>`;
    }
}

// Render Cards
function renderCards(items) {
    if (items.length === 0) {
        cardsContainer.innerHTML = `<p class="text-gray-600 col-span-full">No ${currentView} found.</p>`;
        return;
    }

    cardsContainer.innerHTML = "";
    items.forEach(item => {
        const card = document.createElement("div");
        card.className = "bg-white p-4 rounded shadow relative";

        card.innerHTML = `
            <h2 class="font-bold text-lg mb-2">${item.name}</h2>
            ${currentView === "products" ? `<p class="mb-2">${item.description}</p>
            <p class="mb-2 font-semibold">$${item.price}</p>` : `<p class="mb-2">${item.discription}</p>`}
            <div class="absolute top-2 right-2 flex space-x-1">
                <button class="editBtn px-2 py-1 bg-yellow-400 rounded hover:bg-yellow-500" data-id="${currentView==='categories'?item.categoryId:item.productId}">Edit</button>
                <button class="deleteBtn px-2 py-1 bg-red-500 text-white rounded hover:bg-red-600" data-id="${currentView==='categories'?item.categoryId:item.productId}">Delete</button>
            </div>
        `;
        cardsContainer.appendChild(card);
    });

    // Edit & Delete events
    document.querySelectorAll(".editBtn").forEach(btn => btn.addEventListener("click", handleEdit));
    document.querySelectorAll(".deleteBtn").forEach(btn => btn.addEventListener("click", handleDelete));
}

// Add/Edit Handler
addBtn.addEventListener("click", async () => {
    const name = prompt("Enter name:");
    if (!name) return alert("Name is required!");
    
    if(currentView==="categories"){
        const discription = prompt("Enter description:") || "";
        await saveItem({name, discription}, "categories");
    } else {
        const description = prompt("Enter description:") || "";
        const price = parseFloat(prompt("Enter price:") || 0);
        const categoryId = prompt("Enter Category ID:");
        await saveItem({name, description, price, categoryId}, "products");
    }
    loadData();
});

// Save Item
async function saveItem(payload, view) {
    try {
        const res = await fetch(`${apiBase}/${view}`, {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(payload)
        });
        const json = await res.json();
        if (!json.success) throw new Error(json.message || "Error saving item");
        alert(`${view.slice(0,-1)} saved successfully!`);
    } catch(err) {
        alert(err.message);
    }
}

// Edit Handler
async function handleEdit(e) {
    const id = e.target.dataset.id;
    const newName = prompt("Enter new name:");
    if (!newName) return;

    if(currentView==="categories"){
        const newDiscription = prompt("Enter new description:") || "";
        await updateItem(id, {name:newName, discription:newDiscription}, "categories");
    } else {
        const newDescription = prompt("Enter new description:") || "";
        const newPrice = parseFloat(prompt("Enter new price:") || 0);
        const newCategoryId = prompt("Enter Category ID:");
        await updateItem(id, {name:newName, description:newDescription, price:newPrice, categoryId:newCategoryId}, "products");
    }
    loadData();
}

// Update Item
async function updateItem(id, payload, view) {
    try {
        const res = await fetch(`${apiBase}/${view}/${id}`, {
            method: "PUT",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(payload)
        });
        const json = await res.json();
        if (!json.success) throw new Error(json.message || "Error updating item");
        alert(`${view.slice(0,-1)} updated successfully!`);
    } catch(err) {
        alert(err.message);
    }
}

// Delete Handler
async function handleDelete(e) {
    const id = e.target.dataset.id;
    if(!confirm("Are you sure to delete?")) return;

    try {
        const res = await fetch(`${apiBase}/${currentView}/${id}`, {method:"DELETE"});
        const json = await res.json();
        if (!json.success) throw new Error(json.message || "Error deleting item");
        alert("Deleted successfully!");
        loadData();
    } catch(err) {
        alert(err.message);
    }
}

// Initial Load
loadData();
