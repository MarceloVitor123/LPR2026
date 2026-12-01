#include <iostream>
#include <string>
#include <vector>

using namespace std;

// Declaração antecipada para que Reserva conheça o tipo Cliente
class Cliente;

class Reserva {
public:
    int id;
    string data;
    Cliente* cliente; // d) Referência ao cliente que fez a reserva

    Reserva(int id, const string& data, Cliente* cliente = nullptr)
        : id(id), data(data), cliente(cliente) {}
};

class Cliente {
public:
    string nome;
    vector<Reserva*> reservas; // b) Um cliente pode ter várias reservas

    Cliente(const string& nome) : nome(nome) {}

    // c) Método para adicionar uma reserva à lista do cliente
    void adicionarReserva(Reserva* reserva) {
        if (reserva != nullptr) {
            reserva->cliente = this;
            reservas.push_back(reserva);
        }
    }

    // e) Método para listar todas as reservas do cliente
    void listarReservas() const {
        cout << "Reservas de " << nome << ":" << endl;
        for (const Reserva* r : reservas) {
            if (r != nullptr) {
                cout << " - Reserva #" << r->id << " | Data: " << r->data << endl;
            }
        }
    }
};

int main() {
    Cliente c1("Ana");
    Reserva r1(101, "2026-12-10", &c1);
    Reserva r2(102, "2026-12-15", &c1);

    c1.adicionarReserva(&r1);
    c1.adicionarReserva(&r2);

    c1.listarReservas();

    return 0;
}