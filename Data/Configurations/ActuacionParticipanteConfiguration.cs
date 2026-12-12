using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace e_violenciagen.Models;

/// <summary>
/// Configuración de la relación muchos-a-muchos entre
/// Actuacion y PersonaInstitucion.
/// </summary>
public class ActuacionParticipanteConfiguration
    : IEntityTypeConfiguration<ActuacionParticipante>
{
    public void Configure(
        EntityTypeBuilder<ActuacionParticipante> builder)
    {
        // =====================================================
        // CLAVE PRIMARIA COMPUESTA: EVITAR DUPLICADOS
        // =====================================================

        builder.HasKey(x => new
        {
            x.ActuacionId,
            x.UsuarioId
        });


        // =====================================================
        // ACTUACIÓN
        // =====================================================

        builder.HasOne(x => x.Actuacion)
            .WithMany(x => x.Participantes)
            .HasForeignKey(x => x.ActuacionId)
            .OnDelete(DeleteBehavior.Cascade);


        // =====================================================
        // USUARIO PROFESIONAL
        // =====================================================

        /*
         * El participante es un usuario de la aplicación
         * (profesional institucional), por lo que UsuarioId
         * es la clave foránea hacia AspNetUsers.
         *
         * Debe configurarse explícitamente: si se omite,
         * EF crea una columna oculta (UsuarioId1) porque
         * el nombre UsuarioId ya está ocupado por otra
         * relación y el alta falla al guardar.
         */
        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.Property(x => x.RolEnActuacion)
            .HasMaxLength(150);


        /*
         * Facilita localizar todas las actuaciones
         * en las que participó un profesional concreto.
         */
        builder.HasIndex(x => x.UsuarioId);
    }
}