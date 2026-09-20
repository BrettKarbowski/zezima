# Use Node alpine for a lightweight development environment
FROM node:20-alpine

WORKDIR /app

# Copy package files and install dependencies
COPY package*.json ./
RUN npm install

# Copy the rest of the application files
COPY . .

# Expose the standard Vue Vite development port
EXPOSE 5173

# Start the Vue development server
CMD ["npm", "run", "dev", "--", "--host"]